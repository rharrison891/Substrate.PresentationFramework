# Computed collection dependencies

26 December 2026 · Preview.4 development review · local iteration 27

**Ready for Preview.4 integration testing.** The existing registration now
updates both ordinary listeners and WPF bindings when an observable collection
changes. No public version changed and no packages were published.

## Reproduction and developer usage

Previously, `Get<T>()` initialized per-instance storage. A changed `Set<T>()`
or manual `OnPropertyChanged` resolved the registered names and traversed the
computed dependency graph. Mutating an existing collection did neither.
A getter-only property might never enter storage at all. Eleven of the
first twelve collection regressions failed against that implementation.
In WPF the conditional presenter stayed on “Empty” after the first add.

### Before

For a getter-only source, a model could forward the event manually.

```csharp
public MainViewModel()
{
    Items.CollectionChanged += (_, _) => OnPropertyChanged(nameof(HasItems));
}
```

### After

Remove that forwarding handler to avoid duplicate notifications. The existing
factory is `ObservableProperty.RegisterComputed<T>()`. It returns the
`ComputedProperty` metadata.

```csharp
using System.Collections.ObjectModel;
using Substrate.Core;

public sealed class MainViewModel : SubstrateObject
{
    public static readonly ComputedProperty HasItemsProperty =
        ObservableProperty.RegisterComputed<MainViewModel>([nameof(Items)]);

    public ObservableCollection<string> Items { get; } = [];
    public bool HasItems => Items.Count > 0;
}
```

```xml
<s:SubstrateConditionalControl xmlns:s="https://substrate.dev/wpf"
                               Predicate="{Binding HasItems}"
                               TrueContent="Results available"
                               FalseContent="No results" />
```

With this model as the data context, `Items.Add("first")` displays “Results
available” and `Items.RemoveAt(0)` restores “No results”. The package
consumer asserts the visible text in the presenter after each change.

## Dispatch and lifetime

- The first `PropertyChanged` listener initializes registrations across the
  type hierarchy and starts collection observation. This allows instance
  initializers and constructors to populate getter-only sources before a
  binding subscribes. Core never calls derived getters in its base constructor.
- The registration cache contains direct source names, unbound getter
  invokers and dependency plans. Discovery includes inherited properties.
  No owner instance or per-instance collection is stored in this cache.
  Getters run outside the registration lock. Scalar-only models allocate
  no collection tracker.
- Each owner shares one subscription per publisher by reference identity.
  A publisher keeps a weak reference to the owner through the handler. The
  last listener's removal detaches immediately. A dead owner's remaining
  handler removes itself on the next event. The handler can remain on an
  idle publisher until then.
- Add, remove, replace, move and reset each dispatch the affected computed
  names once per collection event, even if a result stays equal. The source
  property still points to the same object and is omitted. Aliases share a
  combined dependency traversal so diamonds, chains and mixed inputs retain
  the existing order and deduplication rules.
- A successful reference write refreshes subscriptions after storage and
  before the changed callback. Replacement, including either direction
  through null, keeps source-first notification. An old handler already in
  the event's invocation list ignores the event after detachment. A shared
  publisher remains active for any other names that still refer to it.
- Ordinary collection events reuse dependency plans and do not rediscover
  members or read the publishing getter. A downstream collection-valued
  computed source can be read again to follow a changed reference.

## Verification

Both solutions were rebuilt with warnings treated as errors. Each build
finished with zero warnings and zero errors. Restore separately when changing
Substrate configurations. An extra Debug build that reused Release restore
assets lacked the test application's Debug-only logging reference. Restoring
for Debug resolved it without a project change.

| Check | Debug | Release |
| --- | ---: | ---: |
| Substrate.Core, including 19 new tests | 58/58 | 58/58 |
| Substrate integration | 22/22 | 22/22 |
| WPF standard run | 30/30 | 30/30 |
| WPF desktop run, including standard tests | 37/37 | 37/37 |
| Kitten.V with iteration 27 | 526/526 | 526/526 |
| Pallas with iteration 27 | 91/91 | 91/91 |
| Independent WPF package consumer, design-time compile and runtime | Passed | Passed |

The final Core suite also passed five consecutive runs per configuration.
Coverage includes custom publishers, initial contents, manual backing fields,
nulls, repeated replacements, all five actions, independent and shared owners,
reentrant callbacks, exceptions, inherited and computed sources, dependency
invalidation, exact counts, negative item-change checks and forced GC.
Both staged control-generation validations passed for 59 eligible controls.
The Kitten solution also passed against its existing iteration 25 default.

### Local packaging

- `scripts/verify.ps1 -Rebuild` ran in both configurations. The local
  `scripts/release.ps1` dry run verified the five Substrate packages under
  the checkout's unchanged development version and exercised its isolated
  WPF consumer in both configurations.
- `Pack-Local.ps1 -Iteration 27` produced five
  `0.1.0-preview.3.dev.27` Substrate packages and Kitten.V
  `0.1.0-preview.1.dev.27`. The script retains the current preview prefixes.
  Kitten.V requires exactly `[0.1.0-preview.3.dev.27]` of Substrate.Core.
  Substrate's internal dependencies reference the same iteration. Core has
  no package dependencies or WPF reference.
- Restored archive SHA-256 hashes matched the local feeds for all six
  packages in the Kitten solution and the `Test-Local.ps1` consumer.
  The standalone generated WPF application passed at runtime. A separate
  copy of `tests/PackageConsumer` restored from the local feeds with only
  package references. It verified all five Substrate archives in Debug
  and the three runtime packages in Release, excluding logging and developer
  tools. Both runs passed the conditional content assertions.
- External dependencies came from the local cache. Online NuGet auditing
  was disabled for these offline checks. The packages reflect the working
  tree, including existing unrelated control edits. No release tag, version
  file or Kitten consumer pin changed.

### Scalar cost

The existing Release `tests/ComputedPerformance` probe on .NET 10 x64
reported the following medians. Timings vary with machine load. The cold
case deliberately invalidates the dependency cache before every write.

| Operation | Before ns/op | After ns/op | Before B/op | After B/op |
| --- | ---: | ---: | ---: | ---: |
| Construct with an immediate listener | 12.6 | 26.3 | 112 | 128 |
| Plain write | 88.6 | 96.3 | 48 | 48 |
| Direct computed write | 134.1 | 132.4 | 72 | 72 |
| Chain | 139.0 | 137.5 | 96 | 96 |
| Diamond | 152.1 | 179.7 | 120 | 120 |
| Cold diamond | 3500 | 5800 | 1616 | 1832 |

Steady-state scalar write allocations were unchanged. First subscription
and repeated late registration have a measurable cost. Use static registration
for normal operation.

## Boundaries and follow-up

- **Item-level property observation is a future enhancement.** Adding,
  removing or replacing an item invalidates a sum. Editing an existing
  item's price alone does not. There is no nested property-path tracking.
- Initialize collection properties before subscribing. Use stable, readable
  instance getters typed as an `INotifyCollectionChanged` implementation,
  `object` or an extensible enumerable. Only a runtime publisher implementing
  the interface is observed. Plain lists do not report mutations.
- Use `Set` or call `OnPropertyChanged(nameof(Items))` after changing a
  backing field. Silent reassignment cannot be detected. A new source
  registered after subscription is discovered on the next subscription
  or model notification. Register during type initialization.
- Dispatch remains synchronous on the originating thread. Keep WPF-bound
  changes on the UI thread. Core adds no dispatcher, batching or finalizer.

## Files

| Area | Files |
| --- | --- |
| Core | `Substrate.Core/ComputedProperty.cs`, `Substrate.Core/SubstrateObject.cs`, `Substrate.Core/CollectionObservation.cs` |
| Core tests | `Substrate.Core.Tests/Properties/ComputedCollectionTests.cs` |
| WPF tests | `Substrate.WpfTests/BindingTests.cs`, `Substrate.WpfTests/Program.cs` |
| Installed-package application | `tests/PackageConsumer/SmokeWindow.xaml`, `tests/PackageConsumer/SmokeWindow.xaml.cs` |
| Documentation | `Substrate.Core/README.md`, [property guide](PROPERTY-INFRASTRUCTURE.md#collection-dependencies), [previous review](COMPUTED-PROPERTIES-REVIEW.md), [release checks](RELEASE.md) and this report |
