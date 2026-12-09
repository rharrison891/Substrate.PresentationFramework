# Development report

This report records an earlier snapshot. See the [framework review](FRAMEWORK-REVIEW.md) for the alpha.3 review and current validation.

Prepared 29 November 2026. Final target: .NET 10 / net10.0-windows; validation host: Linux x64 with SDK 10.0.100 and Windows Desktop reference pack 10.0.0. This report distinguishes executed checks from implemented Windows-only checks. The source solution is the deliverable; generated binaries and build intermediates are intentionally omitted.

## Result and scope

The solution contains an independently reusable generation library, a console interface, ordinary generated WPF classes, foundational property infrastructure, six palettes, two automated test executables and a minimal WPF consuming application.

The initial metadata scan discovers **561** public DependencyObject-derived types across PresentationFramework, PresentationCore and WindowsBase. **59** are eligible within the practical Control/Window scope and **59** control declarations are generated into the single designated C# file. The remaining **502** are excluded: 489 outside initial scope, 6 sealed and 7 abstract. There are no additional constructor/generic exclusions in this particular reference set; those checks are implemented. See [discovery-report.json](discovery-report.json) for every excluded type and reason, the generated control names and per-control event exclusions.

The initial output contains **29 event-command bridges**. The configured event catalogue is Click, TextChanged, SelectionChanged, Checked, Unchecked and ValueChanged. Across all generated types, **6,592 discovered event/control combinations** are excluded by the conservative configured scope. These counts describe this reference pack and configuration, not all possible WPF runtime versions.

## Architecture

| Layer | Decision and reason |
| --- | --- |
| Core | Observable values belong to each instance; static registries retain owner/type metadata only. No DI or third-party MVVM engine. |
| PresentationFramework | WPF storage remains authoritative. The registry maps `(owner type, property name)` to native DP identifiers. Every generated class derives directly from its native WPF counterpart. |
| Generation | Metadata-only Roslyn discovery emits plain records; rules and generation operate on those records. No runtime WPF loading or reflection is needed by discovery. |
| Console | Argument parsing, reporting and orchestration only. The generation library has no console dependency. |
| Validation | Roslyn validates the complete proposed framework plus handwritten Core/framework sources. Optional staged SDK builds validate the complete solution and WPF XAML before commit. |
| Ownership | Two whitelisted outputs, ownership headers, exclusive writer lock, staged bytes, unchanged-file preservation and rollback on ordinary replacement failure. |
| Consumption | The WPF demo references the framework only. No source generator, tool reference, Roslyn package, mandatory container or theme manager. |

The SDK's own Roslyn binaries are private tooling references. This intentionally couples tool builds to the selected SDK and avoids package restores for this initial solution. A later release could replace those references with explicit Roslyn NuGet packages without changing descriptors or rules.

`SourceAnalysis` resolves handwritten class identity with a Roslyn semantic model and records declared fields, properties, methods, events, nested types and constructors. It excludes Generated/bin/obj directories and generated-header source. It does not silently treat generated declarations as manual implementations. Native inherited members are discovered independently from reference symbols.

## Rule implementation and extension

`PropertyRule` is a small configuration record with property name/type/default expression, native ancestor, required existing property, metadata flags, convention flags, exclusions and an optional control-specific override. The engine groups applicable rules by property name. A unique `OnlyControl` rule supersedes broad rules; otherwise competing definitions are errors. Existing native properties are preserved. Handwritten property/command groups suppress generation of their entire group with a visible diagnostic. Conflicts with another generated group or reserved accessor fail the plan.

To add a property, append a rule in `generation.json`, preview, and run `generate --build`. [README.md](../README.md) contains a concrete example. The HoverForeground test removes that rule, generates a baseline, adds it through configuration, and verifies its declarations appear without changing engine architecture. Changed/Coerce/Validate callbacks require exact handwritten method signatures; missing methods are plan errors and malformed signatures are semantic validation errors. Convention resolution at runtime independently checks again.

Custom generation passes can be introduced alongside `GenerationEngine` using the same descriptors, `GenerationPlan`, validation and writer. This version deliberately does not add a plugin loader, DI container, arbitrary output ownership or an inheritance hierarchy of emitter abstractions. Property rules cover the initial extension requirement directly.

## Property system changes

The supplied architectural approach is retained. Essential extensions are:

1. Owner/name validation, suffix normalization and meaningful duplicate/missing-registration errors.
2. Explicit class initialization while resolving through inheritance, so registration is not dependent on an incidental earlier static field read.
3. Native `RegisterReadOnly` and private owner-retained `DependencyPropertyKey` support. The identifier registry never stores keys and cannot return them publicly.
4. SetCurrentValue and ClearValue delegation; protected read-only update helper requires the actual key.
5. Explicit convention callback flags, exact declared-owner signature checks and compiled delegates. Reflection happens during registration; accessors and callback calls do not reflect.
6. Rejection of WPF Changing, unknown flags and duplicate convention/delegate requests.
7. A separate straightforward observable implementation with instance dictionaries, typed metadata, equality, default values, lazy access, callbacks and INotifyPropertyChanged.

Generated helpers use `ClearProperty` rather than `Clear` to avoid the native TextBoxBase.Clear method. Generated accessors otherwise retain the intended `Get<T>()` / `Set(value)` syntax. Registration is not replaced with source generation, alternate WPF storage or a third-party library.

Observable registrations validate defaults. Set validates the proposed value, coerces it, validates the result, checks equality and invokes Changing/Changed around instance storage mutation. Values are typed per property; mismatched generic access raises an error. Observable objects are intended for one UI thread. Shared mutable reference-type defaults follow ordinary metadata sharing semantics; use immutable defaults or initialize per object when an independent collection is needed. No default factory or elaborate property engine has been introduced.

## Event command decisions

Commands are normal ICommand dependency properties. Subscriptions are attached and detached from the owning instance by the command property's changed callback. No constructor is generated for this purpose, no external event publisher retains the control, and command replacement cannot accumulate handlers through this mechanism. Self-owned subscriptions do not require unload/reload bookkeeping; they continue to work after reattachment to a visual tree.

The handler preserves event dispatch, checks CanExecute and selects event args only when the parameter property's effective value source is Default. An explicit null from a local setter, binding or style remains an explicit parameter. Routed events are not marked handled, and event command CanExecute is not used to change the control's enabled state.

Only void delegates with exactly `(object, EventArgs-derived)` and no ref/out parameters are eligible. Other shapes receive an exclusion reason if selected. Default configuration intentionally excludes focus, mouse/keyboard, rendering, loading/unloading and other lifecycle events. Cancellation-oriented semantics, handled-event interception, static events, arbitrary delegate adaptation, async execution state and context/progress management are unsupported. The model records virtual/protected methods for future override emitters; this implementation consistently chooses subscriptions.

## Default styles, native compatibility and themes

Every generated class is partial and directly inherits the native type. Generated styles use native BasedOn resources and introduce no replacement control template. For Control descendants other than bare Control, DefaultStyleKey metadata points to the generated type and ThemeInfo locates Generic.xaml in the source assembly. Generic merges the Light palette and generated default styles. Native template preservation is explicitly covered by the Windows runtime suite, rather than inferred from XAML compilation.

SubstrateWindow keeps Window's native default key and chrome. SubstrateControl keeps Control's native null key; its optional style has no BasedOn because native Control does not register a theme key. This special case was checked against the WPF Control source. It displays using the ordinary Window mechanisms, with no application resource merges. Its empty handwritten partial is available for later F11, panels, overlays and chrome work; none of those features is included. Other generated types, including NavigationWindow, use the normal generated default-style path.

An optional static partial initialization hook permits handwritten work after generated metadata registration. A handwritten static constructor collides with generated initialization and is reported; move that work to the hook. Handwritten instance constructors remain available.

All six palettes contain the same semantic brush/color keys, success/warning/error/info states, disabled/focus/selection states, spacing, radius and typography. Dynamic resource setters assign representative new hover/pressed properties. Those properties are ready for later templates and do not automatically change native rendering. Generic.xaml and all palettes are handwritten-owned and survive regeneration. Runtime theme management, final palettes and artistic decisions are intentionally left for later.

## Validation evidence

| Check | Status |
| --- | --- |
| SDK build of all seven projects, including WPF markup compilation | Executed successfully on Linux with Windows Desktop targeting references; zero warnings/errors |
| Portable executable regression suite | Executed: 14/14 passing |
| Actual CLI integration checks (inspect, preview, invalid output, regeneration, usage errors) | Executed: 5/5 passing; reproducible with scripts/verify-cli.py |
| Staged pre-commit SDK solution build through console validate --build | Executed successfully |
| C# validation of generated source against WPF references | Executed successfully |
| Regeneration byte equality and checked-in output comparison | Executed successfully |
| Additional HoverForeground property rule | Executed successfully |
| Handwritten analysis, group suppression, explicit overrides and rule collisions | Executed successfully |
| Refusal to overwrite handwritten output and invalid-plan preservation | Executed successfully |
| Observable default/coercion/validation/notifications/isolation/collection | Executed successfully |
| All six palettes have identical semantic key sets and parse as XML | Executed successfully |
| WPF bindings, two-way updates, setters, triggers, native callbacks and animation | Implemented Windows STA tests; not executed on Linux |
| Read-only key enforcement and inherited property resolution in actual WPF | Implemented Windows STA tests; not executed on Linux |
| Native event preservation, CanExecute, explicit null and command replacement | Implemented Windows STA tests; not executed on Linux |
| Default style discovery, native templates and live dynamic palette resolution | Implemented Windows STA tests; not executed on Linux |
| Interactive demo appearance and behaviour | Cross-built; not launched on Linux |

Build and execution transcripts are included in [validation/](validation/). The Windows executable contains eight integration scenarios. Run `pwsh ./scripts/verify.ps1` on an interactive Windows machine to complete runtime verification, then launch `Substrate.TestApplication`. The script builds the solution, runs portable tests, runs staged WPF build validation and then runs the STA suite. A Windows GitHub Actions workflow is included but has not been run here. The test application contains no explicit style assignments, consumer resource merges, DI setup or code generation.

## Limitations and next steps

- Linux cannot execute Windows Desktop/WPF. Automatic style discovery and all native runtime behaviour remain an explicit Windows acceptance gate. Cross-compilation proves C#/XAML buildability, not rendered control behaviour.
- Read-only dependency property status is **unknown** from identifier fields alone. Discovery records DependencyPropertyKey evidence where available and otherwise states that runtime metadata is needed. A readonly C# field is not proof of a read-only DP. Runtime reflection enrichment has not been added.
- Discovery enumerates public top-level WPF types; nested types are outside this initial generation catalogue. Only nonabstract/nonsealed/nongeneric Control/Window types with accessible parameterless constructors are generated. Forwarding parameterized-only constructors is deferred.
- Source analysis is not an MSBuildWorkspace project loader. It analyses framework .cs files under the selected root, using default parser preprocessor symbols (inactive branches are not analysed); it does not model custom MSBuild conditions, XAML-generated handwritten partials, custom preprocessor symbols or arbitrary additional project references. The actual staged SDK build remains the stronger integration check.
- The C# validator combines Core and the framework into one validation compilation; the real SDK solution build separately verifies assembly boundaries and project references. Always use `--build` before accepting generated framework changes.
- Multi-file commits roll back ordinary errors but cannot guarantee all-or-nothing recovery after process termination, power loss or filesystem failure during rollback. Use source control. There is no generation watch service or concurrent-source-edit snapshot isolation.
- Handwritten suppression is deliberately by member group/name. It does not semantically prove that every handwritten replacement implements all expected command/property behaviour; developers own that replacement.
- Configuration supports trusted C# expressions, not an untrusted rule language. It does not sandbox builds or application source. Keep configuration in source control.
- Generic.xaml native BasedOn lookup must be verified on each supported Windows theme. UserControl, base Control and presenter controls may have minimal/empty native visuals by design. Generated extended properties do not imply an enhanced template.
- A custom generated CLR namespace also requires updating handwritten XML namespace assembly metadata/resources and then a full build. Configuration does not overwrite handwritten assembly attributes.

Recommended sequence: run the supplied Windows verification, review the small semantic resource catalogue and rule configuration, then introduce handcrafted controls/templates incrementally. Add runtime metadata enrichment only when a concrete generation rule needs it. Extend property rules and tests before considering a graphical studio. Advanced window/command/theme-management features remain outside this assignment.

## Reference notes

- [Microsoft .NET support policy](https://dotnet.microsoft.com/en-us/platform/support/policy) informs the .NET 10 LTS target. Use a current servicing SDK; the recorded SDK baseline is for reproducibility.
- [C# caller information specification](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/attributes) explicitly covers field-initializer member names.
- [WPF resources overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/systems/xaml-resources-overview) and [Style.BasedOn](https://learn.microsoft.com/en-us/dotnet/api/system.windows.style.basedon) inform resource composition and native-style inheritance.

- [WPF Control source](https://source.dot.net/PresentationFramework/System/Windows/Controls/Control.cs.html) confirms the bare base control does not register a DefaultStyleKey.
