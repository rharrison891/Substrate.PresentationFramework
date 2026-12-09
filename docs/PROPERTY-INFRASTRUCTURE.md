# Substrate property infrastructure

Substrate has two property systems. View models use the portable storage and
`INotifyPropertyChanged` implementation in Core. WPF controls use native
dependency properties, with Substrate helpers for registration and lookup.

| Contract | Core observable property | WPF dependency property |
| --- | --- | --- |
| Owner | `SubstrateObject` subclass | `DependencyObject` subclass |
| Value storage | Per-instance dictionary | WPF effective-value store |
| Declaration | CLR wrapper with optional `ObservableProperty<T>` metadata | Public static readonly `DependencyProperty` and typed CLR wrapper |
| Read-only | Getter-only or private setter, with owner methods | Private `DependencyPropertyKey` and public identifier |
| Change notification | `INotifyPropertyChanged.PropertyChanged` | Native property engine and metadata callbacks |
| Inheritance | Metadata lookup walks base types | Owner lookup walks base types. Value inheritance follows WPF metadata and the element tree |
| Bindings, resources and animation | CLR source notifications | Native WPF precedence, bindings, references and animation |

## Core observable storage

`SubstrateObject` creates a dictionary for each instance. Each entry stores the
ordinal property name, its declared CLR type and its boxed value. `Get<T>()`
looks up the entry and checks its type. On the first read it resolves optional
metadata, puts the default into the instance dictionary and returns it.
Unregistered properties receive `default(T)`. Several instances can share
registered metadata while holding independent values.

The process-wide registry maps the pair of owner type and property name to
typed metadata. It does not store instance values. During lookup, the runtime
runs each owner's type initializer before looking for a registration, starting
at the concrete type. The first matching name wins and a mismatched
`ObservableProperty<T>` produces an error. Treat registration as type
initialization. A late registration cannot refresh defaults already read into
instance storage. Mutable reference defaults are shared, so create each
instance's mutable collections in its constructor or an instance initializer.

Use the same type argument for registration, reads and writes. The CLR wrapper
lets the compiler infer the type for `Set(value)`. `CallerMemberName` supplies
the wrapper name for reads and writes. An explicit name is useful from another
method, for example `Set(value, nameof(Count))`. Core strips a terminal
`Property` suffix at registration, so a static `CountProperty` field registers
`Count`.

```csharp
using Substrate.Core;

public sealed class CounterViewModel : SubstrateObject
{
    private static readonly ObservableProperty<int> CountProperty =
        ObservableProperty.Register<int, CounterViewModel>(
            defaultValue: 0,
            callbacks: PropertyCallbacks.Validate | PropertyCallbacks.Coerce | PropertyCallbacks.Changed);

    public int Count { get => Get<int>(); private set => Set(value); }
    public void Increment() => Count++;

    private static bool OnCountValidate(int value) => value >= 0;
    private int OnCountCoerce(int value) => Math.Min(value, 100);
    private void OnCountChanged(int oldValue, int newValue) =>
        System.Diagnostics.Debug.WriteLine($"{oldValue} -> {newValue}");
}
```

Core checks the registered default with the validator. A first read does not
coerce the default or raise change events. Each `Set` resolves metadata and
then performs these steps.

1. Validate the proposed value.
2. Coerce it if a coercer is registered, then run the validator on the effective value. Validators should be pure because they may run twice on the same value.
3. Read the old value and compare it with the effective value using `EqualityComparer<T>.Default`. Equal values return `false` from `Set`.
4. Invoke `Changing` while the old value is still stored, then store the effective value.
5. Invoke `Changed`, raise `PropertyChanged` with the wrapper name and return `true`.

Callbacks run synchronously. A throwing `Changing` callback prevents the write.
A throwing `Changed` callback propagates after storage and can interrupt
notification. Keep callbacks bounded and avoid setting the same property
recursively. The instance dictionary is for single-threaded view-model access.

## WPF registration and accessors

Use `Property.Register<T, TOwner>()` to create the native
`FrameworkPropertyMetadata` and call WPF registration. `flags` supports
standard metadata options such as `AffectsMeasure`, `Inherits`, and
`BindsTwoWayByDefault`. WPF validates the default, applies precedence and
coercion, and calls the changed delegate when the effective value changes.
Use WPF validation rules or a view-model error interface when validation
depends on a binding or instance state.

The WPF registry stores only dependency property identifiers. The helper
`Property.Resolve(ownerType, name)` looks up an identifier by exact name,
walking owner classes. The generated wrappers call `GetValue`, `SetValue`,
`SetCurrentValue`, and `ClearValue` through that identifier. Use the native
identifier for inherited WPF properties such as `TextBox.TextProperty`, and for
properties registered directly with WPF. For raw `DependencyObject` subclasses,
call the static `Property` helpers or the regular WPF methods.

WPF registration strips the `Property` or `PropertyKey` suffix from the
calling field name. Keep the key private and expose its `DependencyProperty`
for bindings, triggers and observation. Name-based `Set` sets a local value
and can replace an existing binding. Use `SetCurrent` for an internal
programmatic update that should preserve the value source. Whether the
update writes to the view model depends on binding mode and trigger.
`ClearProperty(nameof(Foo))` clears the local value or expression, allowing
inherited, styled or default values to take effect again.

```csharp
using System.Windows;
using Substrate.Core;
using Substrate.PresentationFramework.Controls;
using Substrate.PresentationFramework.Properties;

public sealed class LimitEditor : SubstrateTextBox
{
    public static readonly DependencyProperty LimitProperty =
        Property.Register<int, LimitEditor>(
            defaultValue: 10,
            flags: FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
            callbacks: PropertyCallbacks.Validate | PropertyCallbacks.Coerce | PropertyCallbacks.Changed);

    private static readonly DependencyPropertyKey IsZeroPropertyKey =
        Property.RegisterReadOnly<bool, LimitEditor>(false);
    public static readonly DependencyProperty IsZeroProperty = IsZeroPropertyKey.DependencyProperty;

    public int Limit { get => Get<int>(); set => Set(value); }
    public bool IsZero => Get<bool>();

    public void ResetLimit() => SetCurrent(10, nameof(Limit));

    private static bool OnLimitValidate(int value) => value >= 0;
    private int OnLimitCoerce(int value) => Math.Min(value, 100);
    private void OnLimitChanged(int oldValue, int newValue) =>
        SetReadOnly(IsZeroPropertyKey, newValue == 0);
}
```

WPF can update a dependency property without calling the CLR setter. Keep
binding-related side effects in metadata callbacks or native overrides. Keep
wrappers thin. A read-only dependency property may serve as a binding source
and be updated by its owner using `SetValue(key, value)` or `SetReadOnly`.

## Callback discovery

Callback discovery is opt-in per registration. Use a named delegate argument
such as `changed: (owner, oldValue, newValue) => ...`, or use the corresponding
`PropertyCallbacks` flag to discover a convention method. Supplying both for
one callback is an error. Discoverable methods must be declared on the
registration owner. Public and non-public, non-generic methods are supported.
Lookup requires one exact parameter and return type match and compiles a
delegate during registration. The accessor path invokes that delegate
directly.

| Flag | Exact method on the owner | Supported systems |
| --- | --- | --- |
| `Changing` | `void OnFooChanging(T oldValue, T newValue)` | Core |
| `Changed` | `void OnFooChanged(T oldValue, T newValue)` | Core and WPF |
| `Coerce` | `T OnFooCoerce(T value)` | Core and WPF |
| `Validate` | `static bool OnFooValidate(T value)` | Core and WPF |

WPF has no pre-change metadata callback. Its validation delegate is global to
the property and receives the value without a target instance. Put
instance-dependent normalization in coercion. Test registrations and default
values early, because failures during CLR type initialization can surface as
`TypeInitializationException` or XAML load errors.
[WPF dependency property callbacks and validation](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/properties/dependency-property-callbacks-and-validation).

## Code generation guidance

- Emit CLR wrappers for view-model state and native dependency properties for WPF control state. Bind to the public wrapper or identifier.
- Bind emitted names consistently to the static registration fields, callback names and CLR wrappers. Use explicit names for code emitted outside a wrapper.
- Emit typed delegates when callback targets are already known at generation time. This keeps signature checking in the compiler. Keep convention registration available for existing handwritten consumers.
- Choose `SetCurrentValue` when emitted control behavior should preserve an existing binding or resource expression. Use `SetValue` for a deliberate local value, and retain private keys for read-only properties.
- Verify callback ordering, native property precedence, deferred updates, validation failures and the same XAML from a project reference and a package reference.
