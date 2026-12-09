using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Substrate.Core.Overlays;
using Substrate.Core.Services;
using Substrate.DependencyInjection.Services;
using Substrate.PresentationFramework.Overlays;

namespace Substrate.DependencyInjection;

public static class ServiceCollectionExtensions
{
    #region Framework Registration

    public static IServiceCollection AddSubstrate(
        this IServiceCollection services)
    {
        services.AddSubstrateNavigation();
        services.AddSubstrateOverlays();

        return services;
    }

    #endregion

    #region Navigation

    public static IServiceCollection AddSubstrateNavigation(
        this IServiceCollection services)
    {
        services.TryAddSingleton<IViewModelFactory,
            ServiceProviderViewModelFactory>();

        services.TryAddSingleton<INavigationService,
            NavigationService>();

        return services;
    }

    #endregion

    #region Overlays

    public static IServiceCollection AddSubstrateOverlays(
        this IServiceCollection services)
    {
        services.TryAddScoped<IOverlayService, OverlayService>();

        return services;
    }

    public static IServiceCollection AddSubstrateOverlay<TOverlay>(
        this IServiceCollection services)
        where TOverlay : class, IOverlayable
    {
        services.TryAddEnumerable(
            ServiceDescriptor.Transient<IOverlayable, TOverlay>());

        return services;
    }

    #endregion

    #region Developer Console

    public static IServiceCollection AddSubstrateDeveloperConsole<TConsole>(
        this IServiceCollection services)
        where TConsole : class, IDeveloperConsole
    {
        services.TryAddTransient<IDeveloperConsole, TConsole>();

        return services;
    }

    #endregion
}