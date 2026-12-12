using System.ComponentModel;

namespace Substrate.Core.Services;

/// <summary>Maintains one navigation history for a single attached presenter. Call from the UI context when presenting WPF views.</summary>
public interface INavigationService : INotifyPropertyChanged
{
    #region Presenter

    /// <summary>Attaches the presenter. Detach the previous host before attaching a different one.</summary>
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

    /// <summary>Resolves a destination through the factory. Returns false for vetoed or overlapping navigation.</summary>
    Task<bool> NavigateToAsync<T>(
        object? parameter = null)
        where T : SubstrateViewModel;

    /// <summary>Uses the supplied instance without transferring disposal responsibility.</summary>
    Task<bool> NavigateToAsync(
        SubstrateViewModel viewModel,
        object? parameter = null);

    Task<bool> GoBackAsync();

    Task<bool> GoForwardAsync();

    /// <summary>Runs the current entry's lifecycle again without changing the history.</summary>
    Task<bool> RefreshAsync();

    /// <summary>Resolves a replacement and clears forward history on success.</summary>
    Task<bool> ReplaceAsync<T>(
        object? parameter = null)
        where T : SubstrateViewModel;

    /// <summary>Replaces the current entry with the given instance without pushing the previous entry.</summary>
    Task<bool> ReplaceAsync(
        SubstrateViewModel viewModel,
        object? parameter = null);

    #endregion

    #region History

    void ClearHistory();

    #endregion
}
