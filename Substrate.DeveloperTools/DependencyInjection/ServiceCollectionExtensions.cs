using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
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
