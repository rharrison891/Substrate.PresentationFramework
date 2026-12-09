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
tests a fresh package consumer in Debug and Release. WPF checks require a
Windows desktop.

`Substrate.Tools.Generation` and `Substrate.Tools.Console` own the checked-in
control output. Use the generator's `preview` and `validate --build` commands
to review changes. Add control behavior in handwritten partials and compose
styles in the handwritten dictionaries. Consumers use the compiled assemblies
and resources.

The bundled Material Symbols fonts carry the Apache 2.0 licence and attribution
in the PresentationFramework package. The repository needs an explicit
licence for the framework before public source redistribution.
