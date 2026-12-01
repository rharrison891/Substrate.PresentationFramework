# Substrate.PresentationFramework

A reusable WPF foundation and a repeatable **framework manufacturing tool**. The checked-in framework is ordinary C# and XAML. Applications reference `Substrate.PresentationFramework`; neither Roslyn nor the console tool is part of its dependency graph.

## Quick start

Use Windows with Visual Studio 2026 (the .NET desktop development workload) or a .NET 10 SDK and the Windows Desktop targeting pack. `global.json` specifies the SDK baseline and allows later .NET 10 feature bands. Open `Substrate.sln`.

From the solution directory:

```powershell
dotnet build Substrate.sln -m:1
dotnet run --no-build --project Substrate.Tests -- .
dotnet run --no-build --project Substrate.WpfTests
dotnet run --no-build --project Substrate.TestApplication
```

`Substrate.Tests` and `Substrate.WpfTests` are dependency-free executable test suites, **not test-adapter projects**. Use these commands or `pwsh ./scripts/verify.ps1`; `dotnet test` does not execute these suites. WPF runtime tests create real windows and require an interactive Windows desktop.

Optional extra CLI checks: after building Debug, run `python scripts/verify-cli.py` (Python 3.9+). This checks the actual console executable, including invalid-output preservation.

The tool, Core and portable tests also run on Linux if the .NET 10 and Windows Desktop reference packs are installed. A WPF runtime is not available on Linux. Read [the development report](docs/DEVELOPMENT-REPORT.md) for exactly what was verified.

## Solution

| Project | Responsibility |
| --- | --- |
| `Substrate.Core` | Instance-owned observable values, notifications and shared convention callback resolution |
| `Substrate.PresentationFramework` | WPF property registry, generated native subclasses and XAML resources |
| `Substrate.Tools.Generation` | Roslyn discovery, portable descriptors, handwritten analysis, rules, generation, validation and output ownership |
| `Substrate.Tools.Console` | Small noninteractive command interface |
| `Substrate.Tests` | Portable automated regression suite |
| `Substrate.WpfTests` | STA native WPF integration tests for Windows |
| `Substrate.TestApplication` | Minimal consuming WPF application |

The generation library references the Roslyn assemblies shipped with the SDK. This avoids a NuGet restore dependency and keeps Roslyn confined to development tooling. The framework references only Core. No DI container, consumer source generator or third-party MVVM package is required.

## Console usage

```powershell
dotnet run --no-build --project Substrate.Tools.Console -- list
dotnet run --no-build --project Substrate.Tools.Console -- inspect System.Windows.Controls.TextBox
dotnet run --no-build --project Substrate.Tools.Console -- rules
dotnet run --no-build --project Substrate.Tools.Console -- analyse
dotnet run --no-build --project Substrate.Tools.Console -- preview
dotnet run --no-build --project Substrate.Tools.Console -- validate --build
dotnet run --no-build --project Substrate.Tools.Console -- generate --build
dotnet run --no-build --project Substrate.Tools.Console -- report
```

`discover` and `list` list eligible and excluded types. `inspect` includes inherited members, constructor and override information, dependency property evidence and applicable rules. `analyse` reports handwritten partials, member names and constructors. `report` writes machine-readable counts, exclusions and plan diagnostics to stdout; [the checked-in report](docs/discovery-report.json) contains the initial run.

Every command supports `--root <solution-directory>`, `--config <file.json>` and `--references "<reference-directory>;<reference-directory>"`. Without explicit paths, references are found under `DOTNET_ROOT`, or under the current .NET runtime's installation directory. The default search selects .NET 10 reference packs. For example, explicit reference directories can be `packs/Microsoft.NETCore.App.Ref/10.0.0/ref/net10.0` and `packs/Microsoft.WindowsDesktop.App.Ref/10.0.0/ref/net10.0`.

`init-config` creates defaults at the requested config path and refuses to replace an existing file. `generation.json` is the version-controlled configuration. Exit codes: **0** success, **1** validation/plan errors, **2** usage, environment or I/O errors. Reports go to stdout and diagnostics to stderr.

`preview` performs no writes. `generate` always validates the entire proposed framework C# against WPF references before committing. `--build` additionally copies the solution to a temporary directory, overlays the proposal and performs a real SDK solution build (including WPF XAML) **before** touching live generated files. Use `--build` for release generation. It does not run tests; the verification script does that separately.

## Generated ownership

Only these files can be replaced:

- `Substrate.PresentationFramework/Generated/SubstrateControls.cs`
- `Substrate.PresentationFramework/Generated/DefaultStyles.xaml`

Both carry ownership headers. The writer refuses unowned paths and existing files without the expected header, acquires an exclusive generation lock, stages all bytes, replaces changed files and rolls back replaced files on ordinary I/O exceptions. Identical files are left untouched. This is not a crash-proof filesystem transaction across two files; keep the solution in source control.

Handwritten partials, `Themes/Generic.xaml`, palettes and custom resources are never generated or overwritten. Generated directories and generated-header files are excluded from handwritten analysis. A handwritten property or command group suppresses generation of that group and produces a visible diagnostic. Competing rules or reserved helper collisions fail the plan.

## Adding a property rule

Append an entry to `Rules` in `generation.json`:

```json
{
  "Name": "FocusBackground",
  "Type": "global::System.Windows.Media.Brush?",
  "DefaultValue": "null",
  "RequiresProperty": "Background",
  "Ancestor": "System.Windows.Controls.Control",
  "Flags": "None",
  "Callbacks": "None"
}
```

Then preview and run `generate --build`. No engine change is needed. `HoverForeground` is an existing example, with a regression test demonstrating adding it to a configuration that lacks it. Rules can combine `Ancestor`, `RequiresProperty`, `Exclude` (native full type names), and `OnlyControl`. Exactly one `OnlyControl` rule overrides a broader rule with the same property name; other ambiguities fail. Flags use enum names separated by `|`, e.g. `AffectsRender | BindsTwoWayByDefault`. Type names and default expressions are trusted C# supplied by the framework developer; configuration is not an untrusted-input sandbox.

For `Callbacks: "Changed | Coerce"`, supply exact convention methods in the handwritten partial. The generator checks method existence and validation checks exact signatures. Runtime registration independently checks again. Handwritten resources remain yours to adapt when adding visual behaviour. Property rules do not generate replacement templates.

## Property infrastructure

```csharp
public static readonly DependencyProperty RadiusProperty =
    Property.Register<CornerRadius, SubstrateButton>(
        defaultValue: new CornerRadius(5),
        callbacks: PropertyCallbacks.Changed | PropertyCallbacks.Coerce);

public CornerRadius Radius
{
    get => Get<CornerRadius>();
    set => Set(value);
}

private void OnRadiusChanged(CornerRadius oldValue, CornerRadius newValue) { }
private CornerRadius OnRadiusCoerce(CornerRadius value) => value;
```

Import `Substrate.Core` for callback flags and `Substrate.PresentationFramework.Properties` for WPF registration. Names come from `CallerMemberName`, including field initializers; `Property` and `PropertyKey` suffixes are normalized at registration. Owner/name lookup explicitly initializes declaring types and walks the runtime inheritance chain. WPF exclusively stores DP values. `Get`, `Set`, `SetCurrent`, `ClearProperty` and `SetReadOnly` are protected helpers on generated controls. `ClearProperty` avoids a collision with native `TextBoxBase.Clear()`.

For read-only properties retain a **private** `DependencyPropertyKey` from `Property.RegisterReadOnly<T,TOwner>()`, publish its `DependencyProperty`, and update internally with `SetReadOnly(key,value)`. There is no public registry lookup for keys. Delegate callbacks remain available. Passing both a convention flag and a delegate for the same callback is rejected. `Changing` is rejected for WPF.

Ordinary view models derive from `SubstrateObject`. Unregistered properties work lazily with `Get<T>()`/`Set(value)`. Optional `ObservableProperty.Register<T,TOwner>()` metadata supplies defaults and callbacks. Static metadata contains no framework-owned object instances; each object stores its own values. Observable objects are single-threaded; marshal UI updates through the dispatcher yourself. Observable validation runs before and after coercion, then equality is checked, Changing runs, the value is committed, Changed runs and PropertyChanged is raised. Callback exceptions propagate; a Changed exception occurs after the value is committed.

## Event commands

The initial scope opts in `Click`, `TextChanged`, `SelectionChanged`, `Checked`, `Unchecked` and `ValueChanged`. Applicable controls receive `EventNameCommand` and `EventNameCommandParameter`. Configure event names in `Events`; `ExcludeEvents` accepts event names or `Native.Full.Type.EventName`.

Handlers attach on null-to-command assignment, detach on command-to-null, and detach/attach on replacement. They are self-owned subscriptions, with no static event bus or constructor assumptions. Normal events still fire. `CanExecute` is checked. The default parameter is the event args; any effective non-default parameter source (local value, binding, style, etc.) is respected, including **explicit null**. The handler does not mark routed events handled, change the native control's enabled state, or manage async command execution.

Unconfigured events and unsupported delegate shapes are reported. No attempt is made to turn all WPF input, rendering, lifetime or cancellation-sensitive events into commands. Future rules may choose protected virtual overrides; this version consistently uses subscriptions to avoid intercepting native overrides.

## Default styles and themes

```xml
<s:SubstrateWindow
    xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
    xmlns:s="https://substrate.dev/wpf">
    <s:SubstrateButton Content="Hello" />
</s:SubstrateWindow>
```

No application dictionary merges or explicit styles are needed. For generated controls other than `SubstrateWindow` and the bare `SubstrateControl`, static constructors override `DefaultStyleKey` and `ThemeInfo` enables lookup in `Themes/Generic.xaml`. Generic merges Light and the generated style dictionary. Styles use native types through `BasedOn`; no native templates are replaced. `SubstrateWindow` deliberately keeps Window's native default key and normal chrome. Bare `SubstrateControl` also keeps its native null key; there is no native Control theme style to use as a BasedOn resource. Its generated optional style is available in the dictionary, but is not needed to display it. `SubstrateNavigationWindow` receives its own style key and a native NavigationWindow BasedOn style.

Generated control static initialization offers `static partial void OnSubstrateInitialized()` for handwritten extensions. A handwritten static constructor would collide and is reported; move its work into that partial hook. Handwritten instance constructors are unaffected. The Window partial is reserved for later features; none of the advanced window features are implemented.

All six palettes share semantic `Substrate.Color.*` and `Substrate.Brush.*` keys plus spacing, corner radius and typography. Generated default styles consume hover/pressed resources through dynamic setters on the new properties. Native templates do not automatically use these new properties. Runtime theme management and final visual design remain future handwritten work. If changing the generated CLR namespace, update handwritten `XmlnsDefinition` metadata and any CLR namespace references accordingly and perform `--build` validation.

The Windows tests explicitly check that automatic style lookup preserves native templates. The successful cross-build does **not** substitute for these runtime checks.
