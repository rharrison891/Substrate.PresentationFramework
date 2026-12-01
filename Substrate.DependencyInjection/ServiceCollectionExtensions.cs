using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Substrate.Core.Services;
using Substrate.DependencyInjection.Services;

namespace Substrate.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSubstrate(
        this IServiceCollection services)
    {
        services.AddSubstrateNavigation();

        return services;
    }

    public static IServiceCollection AddSubstrateNavigation(
        this IServiceCollection services)
    {
        services.TryAddSingleton<IViewModelFactory,
            ServiceProviderViewModelFactory>();

        services.TryAddSingleton<INavigationService,
            NavigationService>();

        return services;
    }
}