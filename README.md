# Substrate

Substrate is a modular .NET 10 foundation for WPF applications. It combines
observable view models, native WPF controls, theme palettes, icons, navigation
and overlays. The published baseline for this repository is `0.1.0-alpha.3`.

| Package | Purpose |
| --- | --- |
| [Substrate.Core](https://www.nuget.org/packages/Substrate.Core) | Observable objects, commands, navigation and overlay contracts |
| [Substrate.PresentationFramework](https://www.nuget.org/packages/Substrate.PresentationFramework) | Native control subclasses, property helpers, themes, icons, animations and WPF hosts |
| [Substrate.DependencyInjection](https://www.nuget.org/packages/Substrate.DependencyInjection) | Microsoft DI registration for navigation, overlays and view-model creation |
| [Substrate.DeveloperTools](https://www.nuget.org/packages/Substrate.DeveloperTools) | Optional console and extensible diagnostic tools |

## Quick start

Target `net10.0-windows` and set `<UseWPF>true</UseWPF>` in the application
project.

```powershell
dotnet add package Substrate.PresentationFramework --version 0.1.0-alpha.3
```

```xml
<Window xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:s="https://substrate.dev/wpf"
        Title="Search" Width="400" Height="160">
    <StackPanel Margin="16">
        <s:SubstrateModernTextBox Placeholder="Search"
                                  AutomationProperties.Name="Search query"
                                  LeadingIcon="{s:Material Icon=Search}"
                                  ShowClearButton="True" />
    </StackPanel>
</Window>
```

Controls discover their default styles through WPF. Call
`ThemeManager.Initialize(Theme.Dark)` at startup to apply a palette to the
application, then switch at runtime with `ThemeManager.Apply("Light")`.

## Guides

- [WPF, MVVM, navigation, DI and overlays](docs/USAGE.md)
- [Observable and dependency property infrastructure](docs/PROPERTY-INFRASTRUCTURE.md)
- [Framework review and control coverage](docs/FRAMEWORK-REVIEW.md)
- [Verification and release process](docs/RELEASE.md)

## Build and verify

Run on Windows with the .NET 10 SDK.

```powershell
./scripts/verify.ps1
./scripts/release.ps1
```

The first command builds and runs both regression executables plus staged
generation validation. The second builds Release, packs the libraries and
tests a fresh package consumer in Debug and Release.

The default WPF suite runs on a Windows STA and is the suite used by GitHub
Actions. It discovers `Generic.xaml` styles without an application palette,
applies the templates, and lays out detached controls. It verifies native
editing, automation, virtualization, overlay cleanup, and palette updates.
Navigation uses a hidden Win32 presentation source to exercise WPF's
`Loaded` and `Unloaded` events. The default suite needs the Windows WPF
runtime and a working dispatcher. It does not show or activate a window or
wait for a rendered frame.

Run the additional window-hosted checks from an interactive Windows desktop.

```powershell
dotnet run --project Substrate.WpfTests -- --desktop
```

This mode exercises the template discovery scenario in a shown
`SubstrateWindow`, opens the native ComboBox popup, and sends a synthetic F12
event through the window's keyboard handler. The template test flushes
checkpoints around construction, template application, layout and close.
Desktop mode also logs entry and return for `Window.Show()` and the
`ApplicationIdle` dispatcher wait, along with any source initialization,
activation, load and content-rendered events. Both modes report each test's
duration and keep the 60-second per-test watchdog.

`Substrate.Tools.Generation` and `Substrate.Tools.Console` own the checked-in
control output. Use the generator's `preview` and `validate --build` commands
to review changes. Add control behavior in handwritten partials and compose
styles in the handwritten dictionaries. Consumers use the compiled assemblies
and resources.

The bundled Material Symbols fonts carry the Apache 2.0 licence and attribution
in the PresentationFramework package. The repository needs an explicit
licence for the framework before public source redistribution.
