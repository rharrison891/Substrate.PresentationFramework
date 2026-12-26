# Migrating Dashboard to Substrate logging

Use the coordinated 0.1.0-preview.3.dev.1 packages from the local build feed
or a later release containing the tool. Update the existing Substrate references
together. Reference Substrate.DeveloperTools in Debug. It brings Substrate.Logging
and Microsoft.Extensions.Logging transitively. Align direct Microsoft.Extensions
logging and DI references with 11.0.1 if pinned to older versions.

Remove the old logging project reference, copied logging classes and the local
LogTool, LogView XAML/code-behind and LogViewModel. Remove any generator inputs
for those files. Remove old store, provider and log tool registrations, including
manual AddProvider calls. Keep other logging sinks and application tools.

## Startup

Import Microsoft.Extensions.DependencyInjection, Microsoft.Extensions.Logging
and Substrate.DeveloperTools.DependencyInjection in the Debug build. Keep the
existing AddSubstrate call, window scope and developer console overlay wiring.
Before building the existing root service provider, use the following registration.

```csharp
#if DEBUG
services.AddSubstrateDeveloperTools()
        .AddSubstrateLogTool();
#endif
```

Keep any existing AddDeveloperTool calls chained to the console registration.
Inject ILogger<T> into services. The default minimum is Information. To include
Trace and Debug in the store, configure a provider filter before building.

```csharp
#if DEBUG
services.AddLogging(builder =>
    builder.AddFilter<Substrate.Logging.LoggerProvider>(LogLevel.Trace));
#endif
```

If Dashboard still calls SubstrateLogging.GetLogger, import Substrate.Logging
and call `SubstrateLogging.Initialize(provider.GetRequiredService<ILoggerFactory>());`
immediately after building the root provider, before resolving windows or services.
Call `SubstrateLogging.Reset();` before disposing that provider. Guard both calls
and imports with DEBUG when using Debug-only dependencies.

For logging in Release, keep the application's regular logging services and
packages available outside DEBUG. If the in-memory store is also needed there,
reference Substrate.Logging directly and follow its README registration in the
Release branch. The store retains messages and exceptions until cleared.

## Check the migration

Log one information message before opening the console. Open Runtime > Logs,
check that it appears once, and emit another while the view is open. Toggle
Information off and on, then clear the history. Check that other configured
sinks still receive messages and that Release builds without DeveloperTools.
