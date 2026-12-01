
using System.ComponentModel;

namespace Substrate.Core.Services;

public interface INavigationService : INotifyPropertyChanged
{
    SubstrateViewModel? CurrentViewModel { get; }

    bool IsNavigating { get; }

    Task<bool> NavigateToAsync<T>(
        object? parameter = null)
        where T : SubstrateViewModel;

    Task<bool> NavigateToAsync(
        SubstrateViewModel viewModel,
        object? parameter = null);
}
