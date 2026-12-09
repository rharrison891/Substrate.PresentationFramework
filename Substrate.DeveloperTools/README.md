# Substrate.DeveloperTools

Optional WPF developer console for .NET 10 applications. It presents searchable
tools in a movable, resizable overlay attached to a `SubstrateWindow`.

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
