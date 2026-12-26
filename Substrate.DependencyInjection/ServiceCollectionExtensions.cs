using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Substrate.Core.Overlays;
using Substrate.Core.Services;
using Substrate.DependencyInjection.Services;
using Substrate.PresentationFramework.Overlays;

namespace Substrate.DependencyInjection;

/// <summary>Optional navigation and overlay registrations. Existing service choices are respected.</summary>
public static class ServiceCollectionExtensions
{
    #region Framework Registration

    /// <summary>
    /// Adds navigation and overlay services.
    /// Developer tools are opt-in.
    /// </summary>
    public static IServiceCollection AddSubstrate(
        this IServiceCollection services)
    {
        return services.AddSubstrate(ServiceLifetime.Singleton);
    }

    /// <summary>
    /// Adds navigation with the specified lifetime
    /// and scoped overlay services.
    /// </summary>
    public static IServiceCollection AddSubstrate(
        this IServiceCollection services,
        ServiceLifetime navigationLifetime)
    {
        services.AddSubstrateNavigation(navigationLifetime);
        services.AddSubstrateOverlays();

        return services;
    }

    #endregion

    #region Navigation

    /// <summary>Registers a singleton navigator and factory unless previously registered. Use the lifetime overload for per-window navigation.</summary>
    public static IServiceCollection AddSubstrateNavigation(
        this IServiceCollection services)
    {
        return services.AddSubstrateNavigation(
            ServiceLifetime.Singleton);
    }

    /// <summary>Registers the navigation service and view model factory with the specified lifetime unless already registered.</summary>
    public static IServiceCollection AddSubstrateNavigation(
        this IServiceCollection services,
        ServiceLifetime lifetime)
    {
        services.TryAdd(ServiceDescriptor.Describe(
            typeof(IViewModelFactory),
            typeof(ServiceProviderViewModelFactory),
            lifetime));

        services.TryAdd(ServiceDescriptor.Describe(
            typeof(INavigationService),
            typeof(NavigationService),
            lifetime));

        return services;
    }

    #endregion

    #region Overlays

    /// <summary>Registers a scoped overlay service. Use a separate scope per window.</summary>
    public static IServiceCollection AddSubstrateOverlays(
        this IServiceCollection services)
    {
        services.TryAddScoped<IOverlayService, OverlayService>();

        return services;
    }

    /// <summary>Adds a transient overlay type to the window's overlay collection.</summary>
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

    /// <summary>Registers the optional console as a transient service.</summary>
    public static IServiceCollection AddSubstrateDeveloperConsole<TConsole>(
        this IServiceCollection services)
        where TConsole : class, IDeveloperConsole
    {
        services.TryAddTransient<IDeveloperConsole, TConsole>();

        return services;
    }

    #endregion
}
