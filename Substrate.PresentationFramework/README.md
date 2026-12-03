# Substrate.PresentationFramework

A native-WPF-based presentation framework for .NET 10 Windows applications.

**Status:** Alpha. Targets `net10.0-windows` and requires WPF.

## Features

- Generated `Substrate*` subclasses of native WPF controls, preserving normal WPF inheritance.
- Concise dependency-property registration and typed accessors.
- Theme resources and runtime switching through `ThemeManager`.
- Icon infrastructure and WPF navigation host with animated transitions.
- Built-in palettes: Default, Light, Dark, Spring, Summer, Autumn and Winter.
- No consumer source generator or Roslyn dependency.

## Install

```powershell
dotnet add package Substrate.PresentationFramework --prerelease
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
    <s:SubstrateButton Content="Save" Width="120" Height="36" />
</Window>
```

## Themes

Apply a built-in palette at application startup:

```csharp
using Substrate.PresentationFramework.Themes;

ThemeManager.Initialize(Theme.Dark);
```

`ThemeManager` also supports registering custom themes and switching palettes at runtime. Theme resources are consumed through WPF resource dictionaries.

## Dependency properties

The framework provides `Property.Register<T, TOwner>()` and generated control helpers such as `Get<T>()` and `Set(...)` for handwritten partial controls. WPF remains the source of truth for dependency-property values, bindings and metadata.

## What's coming in alpha.2?

The current development plan includes additional handwritten controls, control styles and palette refinements. **These are not guaranteed features of the currently published alpha.1 package.** Consult release notes after alpha.2 is published.

## Related packages

- [Substrate.Core](https://www.nuget.org/packages/Substrate.Core) — shared MVVM and observable infrastructure.
- [Substrate.DependencyInjection](https://www.nuget.org/packages/Substrate.DependencyInjection) — optional DI integration.

[Documentation](https://substratesolutions.co.uk) · [Project website](https://substratesolutions.co.uk)

> Prerelease API. WPF functionality must be tested on Windows.
