using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Substrate.Core.Overlays;
using Substrate.DeveloperTools.Controls;
using Substrate.DeveloperTools.Providers;
using Substrate.DeveloperTools.ViewModels;

namespace Substrate.DeveloperTools.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSubstrateDeveloperTools(
        this IServiceCollection services)
    {
        services.TryAddTransient<DeveloperConsoleViewModel>();

        services.TryAddTransient<
            IDeveloperConsole,
            DeveloperConsole>();

        return services;
    }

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