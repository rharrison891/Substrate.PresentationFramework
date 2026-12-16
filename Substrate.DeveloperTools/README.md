# Substrate.DeveloperTools

Optional WPF developer console for .NET 10 applications. It presents searchable
tools in a movable, resizable overlay attached to a `SubstrateWindow`.

```xml
<PackageReference Include="Substrate.DeveloperTools" Version="0.1.0-preview.3"
                  Condition="'$(Configuration)' == 'Debug'" />
```

Reference this package in the configurations that ship diagnostics. To include
it only in Debug, condition the `PackageReference` on
`'$(Configuration)' == 'Debug'` and compile the registration code and tool
providers only in Debug.

```csharp
using Substrate.DependencyInjection;
using Substrate.DeveloperTools.DependencyInjection;

services.AddSubstrate();
services.AddSubstrateDeveloperTools().AddDeveloperTool<StatusTool>();
```

Implement `IDeveloperToolProvider` to supply a name, category, order, icon and
`CreateView()` method. Build the service provider, then resolve the window
from its own scope. Supply `IOverlayService`, `IEnumerable<IOverlayable>`
and the optional `IDeveloperConsole` to the `SubstrateWindow` constructor.

Set `CanShowDevConsole` to enable the F12 shortcut. The Release build of
PresentationFramework defaults it to `false`. The window can also show the
console through `ShowOverlay<IDeveloperConsole>()` after the template applies.
F12 moves focus inside the active console. Closing restores the previous
editor when it is still available. Each tool view is cached per console.
Bind dynamic content to observable state and release resources with the
window's service scope.

## Licence

Substrate.DeveloperTools is licensed under MIT. The package includes the full text in `LICENSE`.
