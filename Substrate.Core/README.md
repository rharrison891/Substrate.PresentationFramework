# Substrate.Core

Presentation-independent infrastructure for applications built with Substrate.

**Status:** Alpha. Requires .NET 10. Does not require WPF.

## Features

- `SubstrateObject`: observable property storage and `INotifyPropertyChanged` support.
- `ObservableProperty`: optional registered metadata, defaults and convention-based callbacks.
- `SubstrateViewModel`: base view-model lifecycle infrastructure.
- `INavigationService` / `NavigationService`: asynchronous view-model navigation, history, back/forward and refresh support.
- Navigation entries, navigation modes and view-model factory contracts.

## Install

```powershell
dotnet add package Substrate.Core --prerelease
```

## Observable properties

Derive your view model from `SubstrateObject` (or the appropriate Substrate view-model base) and use its property helpers:

```csharp
using Substrate.Core;

public sealed class CustomerViewModel : SubstrateObject
{
    public string? Name
    {
        get => Get<string?>();
        set => Set(value);
    }
}
```

The property helpers raise change notifications when values change. Registered metadata is optional; the framework stores values per instance.

## Navigation

`INavigationService` exposes asynchronous navigation operations and history state. Applications can use it directly or register the services via the optional `Substrate.DependencyInjection` package.

## Related packages

- [Substrate.PresentationFramework](https://www.nuget.org/packages/Substrate.PresentationFramework) — WPF controls, themes and navigation host.
- [Substrate.DependencyInjection](https://www.nuget.org/packages/Substrate.DependencyInjection) — Microsoft DI integration.

[Documentation](https://substratesolutions.co.uk) · [Project repository](https://substratesolutions.co.uk)

> Prerelease API. Verify compatibility before upgrading between alpha versions.
