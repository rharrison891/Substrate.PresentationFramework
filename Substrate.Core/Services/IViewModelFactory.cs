namespace Substrate.Core.Services;

public interface IViewModelFactory
{
    SubstrateViewModel Create(Type viewModelType);
}
