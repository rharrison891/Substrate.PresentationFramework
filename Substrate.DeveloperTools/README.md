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

## Application logs

In builds that include the logging tool, call
`services.AddSubstrateDeveloperTools().AddSubstrateLogTool();` before building
the service provider. This registers Microsoft logging services, a singleton
Substrate.Logging.LogStore, its provider and the Runtime → Logs view. Existing
providers and filters remain active. Inject ILogger<T> into application code.
The store retains accepted entries until cleared, even while the view is closed.

## Binding Explorer

Register the tool before building the service provider. Logs is optional.

```csharp
#if DEBUG
services.AddSubstrateDeveloperTools()
    .AddSubstrateLogTool()
    .AddSubstrateBindingTool();
#endif
```

Open F12 and select Runtime / Binding Explorer. Select a window, DataContext
or source by its session-local number. Search the details or show errors only.
Refresh after navigation, opening a window or scrolling virtualized items.
Only use this in trusted sessions. Displayed values can contain private data.

The explorer discovers instantiated WPF expressions in visible application
windows on the current application dispatcher. It skips the developer console.
It checks local dependency properties and public dependency property fields
on template children. It can miss style setters, attached template properties,
separate popups, nonvisual objects and optimized TemplateBinding references.
A composite child shows the final target value shared with its parent.
An inactive PriorityBinding alternative can have an unresolved path.

The visible view samples known targets once per second. WPF transfer events
require binding opt-in and do not cover all status changes. The explorer
leaves bindings unchanged. Hiding or unloading stops the timer and clears
snapshots. Weak target references and weak identity keys allow collection.
There is no application-wide listener, trace hook or continuous tree walk.

Source storage is a dependency property value or a compiler-generated backing
field, which may differ from a computed getter. Arbitrary getters, commands,
converters and application formatting methods are never called explicitly.
Complex values show a type, and strings are limited to 256 characters.
Default mode and trigger are displayed as declared. Validation content and
WPF status may be the only error information available.

Kitten's BindingInfo and BindingResolutionInfo describe declarations and
semantic resolution. They cannot distinguish realized instances or reliably
map a runtime property back to its author. The tool therefore requires no
Kitten package and leaves ownership unavailable. A future optional mapping
could associate declarations with runtime targets using stable member IDs.
