# Substrate

Substrate is a modular .NET 10 foundation for WPF applications. It combines
observable view models, native WPF controls, theme palettes, icons, navigation
and overlays. The package links and installation example target
`0.1.0-preview.4`. See [Preview.4 development changes](docs/USAGE.md#preview4-development-changes)
for the current checkout and migration requirements.

[Project website](https://substratesolutions.co.uk) · [Contributing](CONTRIBUTING.md) · [Security](SECURITY.md)

| Package | Purpose |
| --- | --- |
| [Substrate.Core](https://www.nuget.org/packages/Substrate.Core/0.1.0-preview.4) | Observable objects, commands, navigation and overlay contracts |
| [Substrate.PresentationFramework](https://www.nuget.org/packages/Substrate.PresentationFramework/0.1.0-preview.4) | Native control subclasses, property helpers, themes, icons, animations and WPF hosts |
| [Substrate.DependencyInjection](https://www.nuget.org/packages/Substrate.DependencyInjection/0.1.0-preview.4) | Microsoft DI registration for navigation, overlays and view-model creation |
| [Substrate.Logging](Substrate.Logging/README.md) | In-memory logging provider and shared history ([migration guide](docs/DASHBOARD-LOGGING.md)) |
| [Substrate.DeveloperTools](https://www.nuget.org/packages/Substrate.DeveloperTools/0.1.0-preview.4) | Optional console and extensible diagnostic tools |

## Quick start

On Windows, install the .NET 10 SDK and use NuGet.org. The WPF template targets `net10.0-windows` with
`UseWPF` enabled. The presentation package brings in Core automatically.

```powershell
dotnet new wpf -n PreviewApp -f net10.0
Set-Location PreviewApp
dotnet add package Substrate.PresentationFramework --version 0.1.0-preview.4
```

```xml
<Window x:Class="PreviewApp.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:s="https://substrate.dev/wpf"
        Title="Search" Width="400" Height="160">
    <StackPanel Margin="16">
        <s:SubstrateLabelledContent Label="Customer">
            <s:SubstrateModernTextBox Placeholder="Search"
                                      AutomationProperties.Name="Search query"
                                      LeadingIcon="{s:Material Icon=Search}"
                                      ShowClearButton="True" />
        </s:SubstrateLabelledContent>
    </StackPanel>
</Window>
```

Replace `MainWindow.xaml` with the example above, keep its generated
code-behind and run `dotnet run`. WPF discovers the default styles.
To share palette keys with application content, import
`Substrate.PresentationFramework.Themes` and call
`ThemeManager.Initialize(Theme.Dark)` in `App.OnStartup` before opening
windows. Switch later with `ThemeManager.Apply("Light")`. DI and developer
tools are optional.

## Guides

- [WPF, MVVM, navigation, DI and overlays](docs/USAGE.md)
- [Observable and dependency property infrastructure](docs/PROPERTY-INFRASTRUCTURE.md)
- [Framework review and control coverage](docs/FRAMEWORK-REVIEW.md)
- [Verification and release process](docs/RELEASE.md)
- [Preview findings, checks and limitations](docs/PREVIEW-REVIEW.md)

## Build and verify

Run on Windows with the .NET 10 SDK.

```powershell
./scripts/verify.ps1
./scripts/release.ps1
```

The first command builds and runs Core MSTests, both regression executables
and staged generation validation. The second repeats these checks in Release, packs the libraries and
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

This mode exercises implicit navigation templates, live selection contrast,
a context menu, a native ComboBox popup and F12 focus transfer in shown
windows. F12 is delivered through the window's keyboard handler. The template test flushes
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

## Licensing

Substrate is available under the [MIT licence](LICENSE). Each NuGet package
declares the MIT expression and includes the licence text at its root.

The bundled Material Symbols Outlined fonts retain their
[Apache 2.0 licence](Substrate.PresentationFramework/Icons/Fonts/Apache-2.0.txt)
and [attribution](Substrate.PresentationFramework/Icons/Fonts/THIRD-PARTY-NOTICES.txt).
The PresentationFramework package includes both files under `licenses/Icons/Fonts/`.
