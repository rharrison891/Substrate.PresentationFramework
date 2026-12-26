# Computed properties engineering report

14 December 2026 · `computed-properties` · working tree based on `662d226`

> This report describes Preview.3. For Preview.4 collection observation,
> see [Collection dependencies](PROPERTY-INFRASTRUCTURE.md#collection-dependencies).

## Recommendation

The feature is ready for final review as a candidate for the next preview.
Keep publication on hold. The dry run intentionally used the unchanged
`0.1.0-preview.2` version, which already identifies different binaries. The
manifest records the current HEAD and cannot identify uncommitted edits.
Rebuild from the approved revision under a distinct approved version before
distribution. The CEO retains merge and publication approval.

## Findings and changes

| Finding | Action |
| --- | --- |
| Exact-owner conflict checks let a derived stored registration collide with a computed name. Two related computed registrations could silently merge their source lists. | Check related owners in both directions under the shared registration lock. Keep sibling types independent and preserve the nearest stored registration. |
| Null names reached suffix handling before validation. An empty input array registered an unreachable getter. | Validate first, reject empty inputs and direct self-references, normalize names and take an immutable, ordinal, deduplicated snapshot. |
| The original recursion could exhaust the call stack on a sufficiently long generated chain. | Keep the original ordinal reverse-postorder traversal using an explicit stack. An active ancestor signals a cycle, while a completed vertex suppresses duplicate diamond events. Only reachable cycles fail. |
| A second initializer walk and a concurrent dictionary emptiness check penalized every changed write, especially across threads. | Request initialization of the full owner hierarchy before first storage and on manual dispatch. Existing instance storage indicates when that first step has run. Continue looking up stored metadata on each write. A null cache identifies the process with no computed registrations. |
| Enumerating nonempty plans through an interface allocated 32 extra bytes per write in the probe. | Iterate the private array directly. Keep standard event arguments and re-read the event for each name so changes to subscriptions take effect. |
| The solution compiled the MSTest project without running it in the release checks. | Run it in the common verification script called by both workflows. Keep its existing non-packable setting. Enforce the four package IDs and test computed bindings in the installed WPF consumer. |

Shared metadata contains types, names and registered callbacks. Stored values
remain in each object's existing dictionary. No per-instance fields, runtime
packages or reflection-based getter discovery were added. The immutable array
implementation is part of the .NET 10 shared framework.

Registration and cold plan construction serialize on one lock. Warm resolutions
read a published cache without taking that lock. A successful computed
registration replaces the entire cache, invalidating negative and inherited
results. A cold reader rechecks the current cache under the lock before
building. An in-flight dispatch can finish with its previous array. Type
initializers, validation, coercion, callbacks and subscribers run outside this
lock. There is no framework lock held across application code or event delivery.

## Public API and behavior

```csharp
public sealed record ComputedProperty(
    Type OwnerType, string Name, IReadOnlyList<string> NotifyOn);

// ObservableProperty
public static ComputedProperty RegisterComputed<TOwner>(
    string[] notifyOn, [CallerMemberName] string name = "")
    where TOwner : SubstrateObject;

// SubstrateObject
protected void OnPropertyChanged([CallerMemberName] string name = "");
```

These are the additions since Preview.2. The experimental signatures are
unchanged. Creating a record alone does not register anything. Immutability
of the source snapshot applies to metadata returned by the registry. A caller
constructing a standalone record controls its own list.

See [property infrastructure](PROPERTY-INFRASTRUCTURE.md#computed-properties)
for complete C# and WPF examples. Registration strips one terminal
`Property` suffix, deduplicates in input order and uses ordinal name matching.
Null inputs raise `ArgumentNullException`. Empty arrays, blank names,
self-dependencies and conflicting registrations raise `ArgumentException`.
Type initialization can wrap errors in `TypeInitializationException`.

1. Validate the proposed value, coerce it, validate the result and compare
   with the stored value. Equal effective values produce no events.
2. Resolve the plan before `Changing`. A reachable cycle throws
   `InvalidOperationException` before mutation or notification.
3. Run `Changing`, store the effective value, then run `Changed`. Earlier
   failures prevent this write. Exceptions after storage leave it committed.
4. Raise the source followed by each reachable computed name once in
   deterministic topological order. The getter **may** have changed. Only
   readers evaluate it. Manual notifications skip storage and callbacks.
   Empty-name broadcasts raise one event.
5. Nested writes execute synchronously with their own plans. A nested write
   can legitimately repeat a name from the outer plan. Subscriber exceptions
   propagate and stop the remaining dispatch. There is no rollback of user
   side effects or of nested writes.

## Verification results

| Check | Final result |
| --- | --- |
| Complete Debug and Release solution rebuilds | Both passed with zero warnings and zero errors |
| Core MSTest | 39/39 in each configuration, including all 19 original tests |
| Portable regression executable | 22/22 in each configuration |
| Staged generation and compilation | Passed in both, 59 controls, no generated changes |
| WPF suite | 27/27 in each configuration. Release desktop mode passed 32/32 including the 27 standard cases |
| Public-only solution restore | All ten projects restored with the repository config, an isolated package directory and HTTP caching disabled. All 24 package provenance entries pointed to NuGet.org |
| Package validation | Exactly four archives. Identity, version, repository, dependencies, frameworks, contents, XML documentation, licences and notices passed |
| Fresh installed-package consumer | Debug and Release restore, archive hash checks, design-time compilation and WPF execution passed. Editing a name refreshed its initial and two caption targets. DeveloperTools stayed out of Release |
| SDK API compatibility | Core package comparison with Preview.2 found no breaking changes, including parameter name checks |
| Binary smoke test | The probe compiled against Preview.2 ran unmodified with the candidate DLL. Its SHA-256 matched the benchmark and Release Core binaries |

The added cases cover both directions of inheritance conflicts, late metadata
after a first read, static initialization, invalid inputs, immutable source
names, reachable cycles, ordering, effective values, getter results, nested
dispatch, subscription changes and exceptions at each write boundary. A
coordinated test pauses a subscriber while another thread registers a base
dependency and verifies both the in-flight and subsequent plans.

The Release manifest for this run is under
`artifacts/release/3160d4cfc29e42718d30c83d3032dde2/packages/`. It lists
`Substrate.Core`, `Substrate.DependencyInjection`,
`Substrate.PresentationFramework` and `Substrate.DeveloperTools`.
Both GitHub workflows reach the tests through `scripts/verify.ps1`, directly
or via `scripts/release.ps1`. These scripts ran locally on Windows. Hosted
Actions and the publication job were not run.

## Performance

Release, Windows x64, .NET SDK 10.0.401, runtime 10.0.12, 24 logical
processors, tiered compilation enabled. The cached Preview.2 Core package
identifies commit `efd0cfd`, matching tag `v0.1.0-preview.2`. The original
branch assembly was built before edits. The final assembly was built from
the revised working tree.

Times are median nanoseconds per operation. The allocation column shows
managed bytes per operation in Preview.2 / original branch / final order.
A dash denotes unavailable functionality or an unmeasured allocation.

| Scenario | Preview.2 | Original branch | Final | B/op |
| --- | ---: | ---: | ---: | ---: |
| Construct and subscribe | 12.4 | 12.5 | 13.6 | 112 / 112 / 112 |
| Unregistered write | 129.7 | 410.4 | 86.3 | 48 / 48 / 48 |
| Registered write | 64.4 | 345.5 | 70.5 | 48 / 48 / 48 |
| Registered, four independent instances | 26.0 | 455.4 | 27.8 | — |
| Unregistered, other types use computed properties | — | 230.6 | 125.2 | — / 48 / 48 |
| Registered, other types use computed properties | — | 164.4 | 99.0 | — / 48 / 48 |
| Direct, one dependant | — | 244.3 | 129.9 | — / 104 / 72 |
| Chain, two dependants | — | 254.6 | 134.6 | — / 128 / 96 |
| Diamond, three dependants | — | 263.7 | 139.1 | — / 152 / 120 |
| Diamond, four independent instances | — | 101.9 | 60.7 | — |
| Cold diamond after invalidation | — | 9,200 | 4,500 | — / 2,728 / 1,616 |

Preview.2 has no computed graph. Its unregistered write is the source-only
comparison for the three graph shapes. In applications with no computed
registrations, ordinary write allocations stayed flat. Registered writes
measured 6.1 ns higher than Preview.2, with overlapping process medians
(54.3–89.5 ns in Preview.2 and 69.9–82.4 ns in the candidate). Treat small
timing differences cautiously. Unregistered writes avoid repeated type
initialization work and lookup on `System.Object`. In a mixed application
unrelated writes still pay a cache lookup. Each additional event accounted
for 24 bytes in this workload.

The [probe](../tests/ComputedPerformance/Program.cs) takes the median of
11 samples after three warmups, then the median across three fresh processes.
Each warm sample performs 400,000 changed integer writes, or constructions,
with one no-op subscriber. Parallel rows divide elapsed time by aggregate
writes across four independent batches using `Parallel.For`. Allocation uses
the current thread counter and is omitted for parallel work. Cold samples
time a single write after adding an unrelated registration outside the timer.
They model a cache miss with warm storage and are especially sensitive to
timer resolution and scheduling. The probe excludes actual getter evaluation,
WPF layout and startup JIT time. These figures describe one machine.

To reproduce, supply the absolute path to the released Core DLL and run
each executable three times. For the original branch, build its Core
assembly separately and supply its absolute path without `Preview2=true`.

```powershell
$env:DOTNET_TieredCompilation = '1'
$preview = "$env:USERPROFILE/.nuget/packages/substrate.core/0.1.0-preview.2/lib/net10.0/Substrate.Core.dll"
dotnet build tests/ComputedPerformance -c Release "-p:CorePath=$preview" -p:Preview2=true -o artifacts/perf/preview
dotnet build tests/ComputedPerformance -c Release -o artifacts/perf/candidate
dotnet artifacts/perf/preview/ComputedPerformance.dll
dotnet artifacts/perf/candidate/ComputedPerformance.dll
```

## Compatibility and remaining risks

- Preview.2 stored registrations, defaults, callback signatures, validation,
  coercion and nearest-owner lookup remain available. The new protected
  `OnPropertyChanged(string)` may cause a hiding warning in source that
  declares the same member. Existing custom notification methods must call
  the base helper to participate in propagation. Earlier initialization of
  a base type can expose existing initializer failures sooner.
- The experimental branch now rejects empty lists and inherited conflicts.
  Applications that used either must correct those declarations. No changes
  were made to Kitten. The earlier CRM trial is background evidence. This
  verification used the Substrate consumer independently.
- Registration is process-wide. The registry retains owner types and callbacks.
  A mixed application also caches owner/source pairs, including misses, until
  invalidation. Use bounded property names. Avoid callbacks that capture
  short-lived instances. There is no deregistration or collectible plugin
  lifetime guarantee.
- Cold resolution scans registrations and builds the applicable graph
  under one lock. Large registries and repeated dynamic registration can
  increase contention and invalidate unrelated plans. The small benchmark
  does not bound this cost. Profile a large generated application before
  considering more indexing or finer-grained invalidation.
- The framework assumes single-threaded use of each instance. Graph cycle
  detection does not guard arbitrary getter recursion, handlers that keep
  writing new values, or circular user type initializers. Avoid exposing
  partially initialized instances. Earlier successful registrations are
  not rolled back if a later field initializer fails.

## Kitten integration specification

1. Analyze getter symbols at generation time on a `SubstrateObject` owner.
   Collect unique, direct, same-instance property reads, including inherited
   sources, generated stored wrappers and other computed getters. Include
   possible inputs from conditional branches. Preserve the CLR getter.
2. Emit one static field on the declaring type. Use a stable source order,
   `nameof` and the conventional field suffix. For example,

   ```csharp
   public static readonly ComputedProperty DisplayNameProperty =
       ObservableProperty.RegisterComputed<CustomerModel>(
           [nameof(LastName), nameof(Initial), nameof(Company)]);
   ```

3. Respect handwritten registrations. Diagnose field/name conflicts, direct
   self-references, detectable cycles and ambiguous terminal `Property`
   names. Skip getters with no observable inputs. Flag unresolved dynamic,
   helper-method, collection or nested-object inputs for explicit handling.
4. Keep existing source setters. Leave transitive expansion, ordering,
   duplicate suppression and event dispatch to Core. Emit no instance
   graph, value cache, reflection or additional notifications.
5. Verify generated code against an approved package containing this API.
   Check exact source-first sequences, actual getter results, inherited
   dependencies, a diamond, unchanged effective inputs and multiple live
   WPF targets.
