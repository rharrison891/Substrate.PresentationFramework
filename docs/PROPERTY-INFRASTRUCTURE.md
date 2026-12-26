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
typed metadata. It does not store instance values. Before the first value
enters instance storage, Core requests initialization of the concrete type
and its base classes, including types with only static field initializers.
Stored lookup starts at the concrete type. The first matching name wins and a mismatched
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
4. Resolve the computed dependencies of the source. A reachable cycle fails here, before the write.
5. Invoke `Changing` while the old value is still stored, then store the effective value.
6. Refresh affected collection subscriptions, invoke `Changed`, raise `PropertyChanged` with the wrapper name followed by its dependants, and return `true`.

Callbacks run synchronously. A throwing `Changing` callback prevents the write.
A throwing `Changed` callback propagates after storage and can interrupt
notification. Keep callbacks bounded and avoid setting the same property
recursively. The instance dictionary is for single-threaded view-model access.

## Computed properties

Preview.3 introduces this API. Register each
getter on its declaring type. List only its direct sources.

```csharp
using Substrate.Core;

public sealed class CustomerModel : SubstrateObject
{
    public string? FirstName { get => Get<string?>(); set => Set(value); }
    public string? LastName { get => Get<string?>(); set => Set(value); }
    public string? Company { get => Get<string?>(); set => Set(value); }

    public static readonly ComputedProperty FullNameProperty =
        ObservableProperty.RegisterComputed<CustomerModel>(
            [nameof(FirstName), nameof(LastName)]);
    public string FullName => $"{FirstName} {LastName}";

    public static readonly ComputedProperty InitialProperty =
        ObservableProperty.RegisterComputed<CustomerModel>([nameof(FirstName)]);
    public string Initial => string.IsNullOrWhiteSpace(FirstName)
        ? string.Empty : FirstName.Trim()[0].ToString().ToUpperInvariant();

    public static readonly ComputedProperty DisplayNameProperty =
        ObservableProperty.RegisterComputed<CustomerModel>(
            [nameof(LastName), nameof(Initial), nameof(Company)]);
    public string DisplayName => $"{LastName}, {Initial} - {Company}";
}
```

Bind directly to these getters. With a customer as the data context, editing
the first name also refreshes the display name through `Initial`.

```xml
<StackPanel>
    <TextBox Text="{Binding FirstName, UpdateSourceTrigger=PropertyChanged}" />
    <TextBlock Text="{Binding FullName}" />
    <TextBlock Text="{Binding DisplayName}" />
</StackPanel>
```

Changing "Ada" to "Anne" still raises `Initial` and `DisplayName`. Computed
notifications indicate **potential** value changes. Core does not compare
results or store computed values. It reads collection sources to track their identity. A
subscriber can read the current value immediately. Use ordinary CLR getters
and keep them free of side effects.

### Registration and dispatch rules

- Names are ordinal and case sensitive. A terminal `Property` suffix is
  stripped once from field and source names at registration. Avoid ambiguous
  CLR names ending in that suffix. Use `nameof` for each source. Unknown
  names are allowed for forward references and manual notifications.
- Registration takes an immutable copy, retaining the first occurrence of
  each normalized source. Supply at least one source. Null or blank names,
  direct self-references and conflicting registrations throw argument errors.
  A static initialization failure can wrap the error in `TypeInitializationException`.
- Base registrations apply to descendants. A computed name must be unique
  among stored and computed registrations along any single inheritance chain,
  regardless of registration order. Siblings may reuse names. Stored-only
  overrides still select the closest registration.
- The source is raised first. Every reachable name follows once, after all
  its affected inputs, including shared targets in a diamond. The order is
  deterministic (reverse postorder with ordinal traversal). Avoid relying on
  the relative order of independent getters. A longer reachable cycle throws
  `InvalidOperationException` before callbacks that change storage or any events.
- For a custom backing field, call `OnPropertyChanged(nameof(Source))` after
  updating it. This performs the same traversal without storage or callbacks.
  A manual empty name broadcasts once. The caller owns any manual write,
  including recovery if dependency resolution fails.
- Each dispatch uses a snapshot. Writes from handlers run synchronously,
  including their own notifications, before outer dispatch resumes. Two
  distinct writes can raise the same getter twice. Subscription changes
  affect later events. Exceptions stop dispatch and propagate to the caller.
  The framework does not roll back a stored value after a handler throws.
- Shared registration and resolution support concurrent access across
  independent instances. A registration invalidates cached plans, including
  inherited and empty ones. Previously resolved notifications can finish on
  their old plans. Register during type initialization and avoid circular
  static initialization or waiting for other threads in initializers.
- Dependencies refer to names on the same object. Forward nested-object
  changes explicitly. There is no property-path tracking, batching or thread
  marshalling.

### Collection dependencies

The Preview.4 development build observes collection changes through
`System.Collections.Specialized.INotifyCollectionChanged`. Declare the
collection as a direct source, including when its reference never changes.

```csharp
using System.Collections.ObjectModel;
using Substrate.Core;

public sealed class Basket : SubstrateObject
{
    public static readonly ComputedProperty HasItemsProperty =
        ObservableProperty.RegisterComputed<Basket>([nameof(Items)]);

    public ObservableCollection<string> Items { get; } = [];
    public bool HasItems => Items.Count > 0;
}
```

Bind `SubstrateConditionalControl.Predicate` to `HasItems`. Adding the first
item selects the true content. Removing the last item selects the false
content. Add, remove, replace, move and reset each raise `HasItems` once,
even when the boolean result stays the same. A collection event raises only
the affected computed names. Aliases of one collection on the same model
share a subscription and a single dependency traversal.

For a replaceable, initially null source, keep the registration and use
these two properties instead.

```csharp
public ObservableCollection<string>? Items
{
    get => Get<ObservableCollection<string>?>();
    set => Set(value);
}

public bool HasItems => Items is { Count: > 0 };
```

Replacing the reference raises `Items` followed by `HasItems`. Core detaches
the old collection and attaches the new one, including transitions through
`null`. When assigning a custom backing field, call
`OnPropertyChanged(nameof(Items))` after assignment.

The first `PropertyChanged` listener starts observation. Initialize sources
before subscribing. Core reads registered instance getters declared as
`INotifyCollectionChanged` implementations, `object` or extensible enumerable
types. Keep getters cheap, stable and free of side effects. Each collection
holds a weak link to the model. Removing the last listener detaches handlers.
Events run synchronously on the thread that changed the collection. For WPF,
make changes on the UI thread.

**Item-level property observation is not supported.** For example, adding or
removing an item invalidates a total computed from `Items`. Changing an
existing item's `Price` alone does not. Tracking individual items is a
future enhancement.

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
