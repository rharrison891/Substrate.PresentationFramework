namespace Substrate.Core.Services;

/// <summary>Supplies view models for type-based navigation.</summary>
public interface IViewModelFactory
{
    /// <summary>Returns a view model for the requested destination type.</summary>
    SubstrateViewModel Create(Type viewModelType);
}
