using Microsoft.Extensions.DependencyInjection;
using Substrate.Core.Services;

namespace Substrate.DependencyInjection.Services;

/// <summary>Resolves registered destinations or activates them using dependencies from the service provider.</summary>
public sealed class ServiceProviderViewModelFactory(
    IServiceProvider serviceProvider) : IViewModelFactory
{
    /// <inheritdoc/>
    public SubstrateViewModel Create(Type viewModelType)
    {
        ArgumentNullException.ThrowIfNull(viewModelType);

        if (!typeof(SubstrateViewModel).IsAssignableFrom(viewModelType))
            throw new ArgumentException(
                "Type must derive from SubstrateViewModel.",
                nameof(viewModelType));

        return (SubstrateViewModel)
            ActivatorUtilities.GetServiceOrCreateInstance(
                serviceProvider, viewModelType);
    }
}
