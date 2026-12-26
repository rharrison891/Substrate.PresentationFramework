# Substrate.Core

Presentation-independent infrastructure for applications built with Substrate.

**Developer preview** for .NET 10. Core runs independently of WPF.

## Features

- `SubstrateObject`: observable property storage and `INotifyPropertyChanged` support.
- `ObservableProperty`: optional registered metadata, defaults and convention-based callbacks.
- `SubstrateCommand<T>` and `AsyncSubstrateCommand<T>`: typed commands with execution-state notifications and cooperative cancellation for asynchronous work.
- `SubstrateViewModel`: base view-model lifecycle infrastructure.
- `INavigationService` / `NavigationService`: asynchronous view-model navigation, history, back/forward and refresh support.
- Navigation entries, navigation modes and view-model factory contracts.
- `IOverlayService`, `IOverlayable` and `IDeveloperConsole`: portable overlay contracts.

## Install

```powershell
dotnet add package Substrate.Core --version 0.1.0-preview.3
```

## Observable properties

Derive your view model from `SubstrateObject` (or the appropriate Substrate view-model base) and use its property helpers:

```csharp
using Substrate.Core;

public sealed class CustomerViewModel : SubstrateObject
{
    public string? Name
    {
        get => Get<string?>();
        set => Set(value);
    }
}
```

The property helpers store typed values per instance and raise
`PropertyChanged` when the effective value changes. To declare a default or
callbacks, register metadata in a static field such as
`ObservableProperty.Register<int, CustomerViewModel>(0, name: "Count")`.
The wrapper for `Count` uses `Get<int>()` and `Set(value)`. Both methods infer
the property name from the caller.

Use named delegates or the optional `PropertyCallbacks` flags. For example,
`Changed` discovers `void OnCountChanged(int oldValue, int newValue)` declared
on the registration owner. `Validate` expects a static predicate, `Coerce`
an instance function from the property type to itself, and `Changing` an
instance callback before storage. Read-only CLR properties can use a private
setter or an owner method that calls `Set(value, nameof(PropertyName))`.

## Computed properties

Preview.3 adds computed notifications. In the customer model above, add a normal
getter and declare its direct sources once on the type.

```csharp
public static readonly ComputedProperty GreetingProperty =
    ObservableProperty.RegisterComputed<CustomerViewModel>([nameof(Name)]);

public string Greeting => string.IsNullOrWhiteSpace(Name) ? "Hello" : $"Hello, {Name}";
```

A change to `Name` raises `PropertyChanged` for `Name`, then `Greeting`.
Other getters can depend on `Greeting`. Each affected name is raised once
per source change, even if several dependency paths reach it. A notification
means the value **may** have changed. Core leaves evaluation to the reader.

### Observable collections

In the Preview.4 development build, register the collection property itself
as a source. A getter-only collection works with the same registration API.

```csharp
using System.Collections.ObjectModel;
using Substrate.Core;

public sealed class MainViewModel : SubstrateObject
{
    public ObservableCollection<string> Items { get; } = [];

    public static readonly ComputedProperty HasItemsProperty =
        ObservableProperty.RegisterComputed<MainViewModel>([nameof(Items)]);

    public bool HasItems => Items.Count > 0;
}
```

With a binding to `HasItems`, adding the first item or removing the last
updates the binding automatically. Core observes `INotifyCollectionChanged`
while the model has `PropertyChanged` listeners. Add, remove, replace, move
and reset each invalidate the dependent getters. To replace the collection,
use a normal `Get`/`Set` wrapper or notify the change to a custom backing field.
Changes to properties of individual items are not observed.

## Commands

Bind a button to a `SubstrateCommand` or `AsyncSubstrateCommand`. Typed
commands reject incompatible arguments and reject null for non-nullable
value types. Call `RaiseCanExecuteChanged()` when a predicate input changes.
Async commands ignore overlapping calls. `Cancel()` requests cooperative
cancellation. Await `ExecuteAsync()` for fault handling in code. With
`ICommand.Execute`, subscribe to `ExecutionFailed` to handle faults or they
propagate to the captured context.

## Navigation

`INavigationService` exposes asynchronous navigation operations and history state. Applications can use it directly or register the services via the optional `Substrate.DependencyInjection` package.

## Licence

Substrate.Core is licensed under MIT. The package includes the full text in `LICENSE`.

## Related packages

- [Substrate.PresentationFramework](https://www.nuget.org/packages/Substrate.PresentationFramework/0.1.0-preview.3) — WPF controls, themes and navigation host.
- [Substrate.DependencyInjection](https://www.nuget.org/packages/Substrate.DependencyInjection/0.1.0-preview.3) — Microsoft DI integration.

[Project repository](https://github.com/rharrison891/Substrate.PresentationFramework)

> Prerelease API. Verify compatibility before upgrading.
