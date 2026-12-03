# Substrate

**A modular .NET 10 foundation for WPF applications.** Substrate combines presentation-independent MVVM infrastructure, native WPF control extensions, themes, icons and navigation, with optional Microsoft dependency injection integration.

> **Status:** Early-access / alpha. APIs and behaviour may change. The published package version in the source snapshot reviewed for this README is `0.1.0-alpha.1`; alpha.2 is in preparation.

## Packages

| NuGet package | Purpose |
| --- | --- |
| [`Substrate.Core`](https://www.nuget.org/packages/Substrate.Core) | Observable objects, navigation contracts and services, view-model infrastructure |
| [`Substrate.PresentationFramework`](https://www.nuget.org/packages/Substrate.PresentationFramework) | Native WPF-derived controls, property helpers, themes, icons, animations and navigation host |
| [`Substrate.DependencyInjection`](https://www.nuget.org/packages/Substrate.DependencyInjection) | Optional integration with `Microsoft.Extensions.DependencyInjection` |

## Getting started

For a WPF application targeting **`net10.0-windows`** with `<UseWPF>true</UseWPF>`:

```powershell
dotnet add package Substrate.PresentationFramework --prerelease
```

Use Substrate controls in XAML:

```xml
<Window xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:s="https://substrate.dev/wpf"
        Title="Substrate example" Width="400" Height="200">
    <Grid>
        <s:SubstrateButton Content="Hello Substrate"
                           Width="160" Height="36" />
    </Grid>
</Window>
```

Substrate controls retain their native WPF inheritance and familiar binding model. More advanced features are opt-in.

## Key capabilities

- **Observable view models:** `SubstrateObject` with convention-based `Get<T>()` and `Set(...)` property helpers.
- **WPF dependency properties:** concise registration through `Property.Register<T, TOwner>()` with optional callbacks.
- **Generated native control subclasses:** source code is checked in; consuming applications do **not** need Roslyn or source generators.
- **Themes:** built-in Default, Light, Dark, Spring, Summer, Autumn and Winter palettes; runtime switching through `ThemeManager`.
- **Icons and navigation:** unified icon infrastructure, animated navigation host and view-model navigation services.
- **Optional DI:** register Substrate navigation services using `services.AddSubstrate()`.

> **Alpha.2 work in progress:** Additional controls and revised Studio palettes are being integrated and reviewed. They are not documented here as shipped features until the release is published.

## Solution layout

| Project | Role |
| --- | --- |
| `Substrate.Core` | Presentation-independent application infrastructure |
| `Substrate.PresentationFramework` | WPF-specific framework and XAML resources |
| `Substrate.DependencyInjection` | Optional DI integration |
| `Substrate.Tools.Generation` | Roslyn-based discovery, rules and deterministic generation |
| `Substrate.Tools.Console` | Generation and validation CLI |
| `Substrate.Tests` | Portable regression executable |
| `Substrate.WpfTests` | Windows WPF integration executable |
| `Substrate.TestApplication` | Framework consumer test application |

## Building and verifying

Requires the **.NET 10 SDK** and Windows Desktop development tooling. On Windows:

```powershell
dotnet build Substrate.sln -m:1
dotnet run --no-build --project Substrate.Tests -- .
dotnet run --no-build --project Substrate.WpfTests
```

The test projects above are standalone executables, **not** `dotnet test` adapter projects. WPF integration tests require an interactive Windows desktop.

For generator usage, regeneration ownership and deeper architecture details, see the repository's [`docs`](docs/) and existing development report.

## Documentation

[Substrate documentation](https://substratesolutions.co.uk) · [NuGet packages](https://www.nuget.org/profiles/Substrate)

## Contributing and licence

Issues and suggestions are welcome once the repository is public. **Before publishing this repository, select and add an explicit `LICENSE` file and verify the licensing of bundled icon fonts and other third-party assets.** Until then, do not assume an open-source licence has been granted.

## Release status

This README describes the architecture verified in the provided source snapshot. Update the release version, test results and newly migrated alpha.2 features after the release-candidate build and review.
