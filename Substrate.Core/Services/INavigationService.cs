using System.ComponentModel;

namespace Substrate.Core.Services;

public interface INavigationService : INotifyPropertyChanged
{
    #region Presenter

    void AttachPresenter(INavigationPresenter presenter);

    void DetachPresenter(INavigationPresenter presenter);

    INavigationPresenter? Presenter { get; }

    #endregion

    #region State

    SubstrateViewModel? CurrentViewModel { get; }

    NavigationEntry? CurrentEntry { get; }

    bool IsNavigating { get; }

    bool CanGoBack { get; }

    bool CanGoForward { get; }

    IReadOnlyList<NavigationEntry> BackHistory { get; }

    IReadOnlyList<NavigationEntry> ForwardHistory { get; }

    #endregion

    #region Navigation

    Task<bool> NavigateToAsync<T>(
        object? parameter = null)
        where T : SubstrateViewModel;

    Task<bool> NavigateToAsync(
        SubstrateViewModel viewModel,
        object? parameter = null);

    Task<bool> GoBackAsync();

    Task<bool> GoForwardAsync();

    Task<bool> RefreshAsync();

    Task<bool> ReplaceAsync<T>(
        object? parameter = null)
        where T : SubstrateViewModel;

    Task<bool> ReplaceAsync(
        SubstrateViewModel viewModel,
        object? parameter = null);

    #endregion

    #region History

    void ClearHistory();

    #endregion
}