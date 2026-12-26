namespace Substrate.Core.Services;

/// <summary>Creates navigation destinations through public parameterless constructors.</summary>
public sealed class DefaultViewModelFactory : IViewModelFactory
{
    /// <inheritdoc/>
    public SubstrateViewModel Create(Type viewModelType)
    {
        ArgumentNullException.ThrowIfNull(viewModelType);

        if (!typeof(SubstrateViewModel).IsAssignableFrom(viewModelType))
        {
            throw new ArgumentException(
                "Type must derive from SubstrateViewModel.",
                nameof(viewModelType));
        }

        return Activator.CreateInstance(viewModelType)
            as SubstrateViewModel
            ?? throw new InvalidOperationException(
                $"Unable to create {viewModelType.Name}.");
    }
}
