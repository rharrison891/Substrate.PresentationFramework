# Substrate.Logging

A .NET Standard 2.0 in-memory provider for Microsoft.Extensions.Logging.
The store retains all accepted entries, including exceptions, until cleared.
Use appropriate filters and avoid logging secrets. Clearing the store does
not clear other providers.

## Startup without WPF

Reference Substrate.Logging and Microsoft.Extensions.Logging. Register these
services before building the application service provider.

```csharp
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Substrate.Logging;

services.AddLogging();
services.AddSingleton<LogStore>();
services.AddSingleton<ILoggerProvider, LoggerProvider>();
```

Inject ILogger<T> into application services. Read LogStore.LogEntries for a
snapshot. EntryPublished runs on the publishing thread.

## WPF developer console

With the matching Substrate.DeveloperTools package, use
`services.AddSubstrateDeveloperTools().AddSubstrateLogTool();` in place of
the three registrations above. This preserves existing logging providers.
Configure levels via the application's logging builder. To support existing
static callers, call `SubstrateLogging.Initialize(provider.GetRequiredService<ILoggerFactory>());`
after building the root provider and `SubstrateLogging.Reset();` before disposal.
