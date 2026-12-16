# Substrate.PresentationFramework

A native-WPF-based presentation framework for .NET 10 Windows applications.

**Developer preview** for `net10.0-windows` with WPF.

## Features

- Generated `Substrate*` subclasses of native WPF controls, preserving normal WPF inheritance.
- Concise dependency-property registration and typed accessors.
- Theme resources and runtime switching through `ThemeManager`.
- Icon infrastructure and WPF navigation host with animated transitions.
- Built-in palettes: Default, Light, Dark, Spring, Summer, Autumn and Winter.
- No consumer source generator or Roslyn dependency.

## Maximised windows

Preview.3 reserves 8 device-independent pixels around the default
`SubstrateWindow` template while maximised, including its title bar and buttons.
Restoring the window removes this inset. Your own Padding still applies inside it.
Remove application workarounds that add the same inset. The fixed value does
not track custom frame metrics or per-monitor changes. Check mixed-DPI displays
and your own replacement templates separately.

## Install

```powershell
dotnet add package Substrate.PresentationFramework --version 0.1.0-preview.3
```

Your project should target Windows and enable WPF:

```xml
<PropertyGroup>
  <TargetFramework>net10.0-windows</TargetFramework>
  <UseWPF>true</UseWPF>
</PropertyGroup>
```

## First control

```xml
<Window xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:s="https://substrate.dev/wpf"
        Title="Example">
    <s:SubstrateLabelledContent Label="Customer">
        <TextBox Text="{Binding SelectedCustomer.FirstName, UpdateSourceTrigger=PropertyChanged}" />
    </s:SubstrateLabelledContent>
</Window>
```

Keep the application's existing x:Class on the window. Assign its
DataContext to your model. Labelled content uses the standard Content
property and inherits context. A local DataContext on a child changes only
that subtree. Implicit data templates for a SubstrateNavigationHost can
live in host, window or application resources. Assign a separate navigation
service to each concurrent host.

## Themes

To expose palette resources to your application, call Initialize from
App.OnStartup before showing your first window.

```csharp
using Substrate.PresentationFramework.Themes;

ThemeManager.Initialize(Theme.Dark);
```

`ThemeManager` also supports registering custom themes and switching palettes
at runtime. WPF discovers default control styles automatically. The assembly
embeds the compiled resource dictionaries and Material Symbols fonts.

## Dependency properties

The framework provides `Property.Register<T, TOwner>()` and generated
control helpers such as `Get<T>()` and `Set(value)`. WPF owns the effective
values, bindings and metadata. Use `SetCurrent` or WPF's `SetCurrentValue`
for internal updates that need to preserve a binding.

## Modern editing and overlays

`SubstrateModernTextBox` supports native text binding, deferred editing
through `CommittedText`, and integer or decimal editing through
`NumericValue`. Use `SubstrateClock` and `SubstrateLabelledContent` for
display. `SubstrateWindow` hosts movable, resizable
`SubstrateDockableControl` overlays. Register them in `OverlayItems` or
through `RegisterOverlay`, then use the window's typed visibility helpers.

## Licensing

Substrate.PresentationFramework is licensed under MIT. The package includes
the full text in `LICENSE`. The bundled Material Symbols Outlined fonts retain
their Apache 2.0 licence and attribution in `licenses/Icons/Fonts/`.

## Preview limitations

Some generated controls use WPF's native template. Extra appearance
properties such as HoverBackground and CornerRadius affect a control only
when its template uses them. Use one committed source for deferred numeric
editing. The Visual Studio designer does not resolve runtime services.

## Related packages

- [Substrate.Core](https://www.nuget.org/packages/Substrate.Core/0.1.0-preview.3) — shared MVVM and observable infrastructure.
- [Substrate.DependencyInjection](https://www.nuget.org/packages/Substrate.DependencyInjection/0.1.0-preview.3) — optional DI integration.

[Documentation](https://github.com/rharrison891/Substrate.PresentationFramework/blob/master/docs/USAGE.md) · [Project website](https://substratesolutions.co.uk)

> Prerelease API. WPF functionality must be tested on Windows.
