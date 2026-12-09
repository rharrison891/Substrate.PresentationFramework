# Substrate.DependencyInjection

Optional `Microsoft.Extensions.DependencyInjection` integration for Substrate applications.

**Status:** Alpha. Targets .NET 10.

## Features

- `AddSubstrate()` for default Substrate service registration.
- `AddSubstrateNavigation()` for navigation-only registration.
- `AddSubstrateOverlays()` for a scoped overlay service.
- `AddSubstrateOverlay<T>()` and `AddSubstrateDeveloperConsole<T>()` for optional overlay types.
- DI-aware view-model creation through `IViewModelFactory`.
- Integration with the `Substrate.Core` navigation service.

## Install

```powershell
dotnet add package Substrate.DependencyInjection --prerelease
```

## Register services

```csharp
using Microsoft.Extensions.DependencyInjection;
using Substrate.DependencyInjection;
using Substrate.Core.Services;

var services = new ServiceCollection();
services.AddSubstrate();

using var provider = services.BuildServiceProvider();
var navigation = provider.GetRequiredService<INavigationService>();
```

`AddSubstrate()` calls `AddSubstrateNavigation()` and
`AddSubstrateOverlays()`. Navigation registration uses `TryAddSingleton`,
so applications can register scoped navigation and a scoped
`IViewModelFactory` first if each window hosts its own navigation stack.
Each navigation service supports one attached presenter.

Create a scope per WPF window. Resolve the window, its `IOverlayService`,
its `IEnumerable<IOverlayable>` and optional `IDeveloperConsole` in the same
scope. Dispose the scope after the window closes. The developer console
implementation lives in the optional `Substrate.DeveloperTools` package.

Register your own view models and application services with the same service collection. This package does not require a WPF application; the WPF navigation host lives in `Substrate.PresentationFramework`.

## Related packages

- [Substrate.Core](https://www.nuget.org/packages/Substrate.Core) — observable and navigation infrastructure.
- [Substrate.PresentationFramework](https://www.nuget.org/packages/Substrate.PresentationFramework) — WPF integration.

[Documentation](https://substratesolutions.co.uk) · [Project website](https://substratesolutions.co.uk)

> Prerelease API. Review release notes before updating.
