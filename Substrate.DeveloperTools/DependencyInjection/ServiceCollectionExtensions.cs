using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Substrate.Logging;
using Substrate.Core.Overlays;
using Substrate.DeveloperTools.Controls;
using Substrate.DeveloperTools.Providers;
using Substrate.DeveloperTools.ViewModels;

namespace Substrate.DeveloperTools.DependencyInjection;

/// <summary>Registers the optional developer console and application tools.</summary>
public static class ServiceCollectionExtensions
{
    /// <summary>Registers a transient console and its view model. Resolve them in the window's overlay scope.</summary>
    public static IServiceCollection AddSubstrateDeveloperTools(
        this IServiceCollection services)
    {
        services.TryAddTransient<DeveloperConsoleViewModel>();

        services.TryAddTransient<
            IDeveloperConsole,
            DeveloperConsole>();

        return services;
    }

    /// <summary>Connects the Logs tool to the application logging pipeline once per service collection.</summary>
    public static IServiceCollection AddSubstrateLogTool(this IServiceCollection services)
    {
        services.AddLogging();
        services.TryAddSingleton<LogStore>();
        services.TryAddEnumerable(ServiceDescriptor.Singleton<ILoggerProvider, LoggerProvider>());
        return services.AddDeveloperTool<LogTool>();
    }

    /// <summary>Registers the optional read-only WPF Binding Explorer.</summary>
    public static IServiceCollection AddSubstrateBindingTool(this IServiceCollection services)
        => services.AddDeveloperTool<BindingTool>();

    /// <summary>Adds a provider once by type. Each console caches a provider's view after first selection.</summary>
    public static IServiceCollection AddDeveloperTool<TProvider>(
        this IServiceCollection services)
        where TProvider : class, IDeveloperToolProvider
    {
        services.TryAddEnumerable(
            ServiceDescriptor.Transient<
                IDeveloperToolProvider,
                TProvider>());

        return services;
    }
}
