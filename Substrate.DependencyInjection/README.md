# Substrate.DependencyInjection

Optional `Microsoft.Extensions.DependencyInjection` integration for Substrate applications.

**Developer preview** for .NET 10.

## Features

- `AddSubstrate()` for default Substrate service registration.
- `AddSubstrateNavigation()` for navigation-only registration.
- `AddSubstrateOverlays()` for a scoped overlay service.
- `AddSubstrateOverlay<T>()` and `AddSubstrateDeveloperConsole<T>()` for optional overlay types.
- DI-aware view-model creation through `IViewModelFactory`.
- Integration with the `Substrate.Core` navigation service.

## Install

```powershell
dotnet add package Substrate.DependencyInjection --version 0.1.0-preview.3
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

The factory resolves registered destinations using their configured lifetime.
It constructs unregistered types with DI constructor arguments. Register
disposable destinations so the container tracks them. The singleton factory
uses the root provider. For window-scoped models, register both services
before calling `AddSubstrate()`.

```csharp
services.AddScoped<IViewModelFactory, Substrate.DependencyInjection.Services.ServiceProviderViewModelFactory>();
services.AddScoped<INavigationService, NavigationService>();
```

Resolve navigation in that window's scope. This package does not require a
WPF application. The WPF navigation host lives in `Substrate.PresentationFramework`.

## Licence

Substrate.DependencyInjection is licensed under MIT. The package includes the full text in `LICENSE`.

## Related packages

- [Substrate.Core](https://www.nuget.org/packages/Substrate.Core/0.1.0-preview.3) — observable and navigation infrastructure.
- [Substrate.PresentationFramework](https://www.nuget.org/packages/Substrate.PresentationFramework/0.1.0-preview.3) — WPF integration.

[Documentation](https://github.com/rharrison891/Substrate.PresentationFramework/blob/master/docs/USAGE.md) · [Project website](https://substratesolutions.co.uk)

> Prerelease API. Review release notes before updating.
