using System.ComponentModel;

namespace Substrate.Core.Services;

/// <summary>Maintains one navigation history for a single attached presenter. Call from the UI context when presenting WPF views.</summary>
public interface INavigationService : INotifyPropertyChanged
{
    #region Presenter

    /// <summary>Attaches the presenter. Detach the previous host before attaching a different one.</summary>
    void AttachPresenter(INavigationPresenter presenter);

    /// <summary>Detaches the presenter if it is still the active one.</summary>
    void DetachPresenter(INavigationPresenter presenter);

    /// <summary>Gets the attached presenter, if any.</summary>
    INavigationPresenter? Presenter { get; }

    #endregion

    /// <summary>Gets the active view model, if any.</summary>
    SubstrateViewModel? CurrentViewModel { get; }

    /// <summary>Gets the active destination and its parameter, if any.</summary>
    NavigationEntry? CurrentEntry { get; }

    /// <summary>Indicates whether a navigation operation is in progress.</summary>
    bool IsNavigating { get; }

    /// <summary>Indicates whether a back destination is available.</summary>
    bool CanGoBack { get; }

    /// <summary>Indicates whether a forward destination is available.</summary>
    bool CanGoForward { get; }

    /// <summary>Gets the entries available for backward navigation.</summary>
    IReadOnlyList<NavigationEntry> BackHistory { get; }

    /// <summary>Gets the entries available for forward navigation.</summary>
    IReadOnlyList<NavigationEntry> ForwardHistory { get; }

    #region Navigation

    /// <summary>Resolves a destination through the factory. Returns false for vetoed or overlapping navigation.</summary>
    Task<bool> NavigateToAsync<T>(
        object? parameter = null)
        where T : SubstrateViewModel;

    /// <summary>Uses the supplied instance without transferring disposal responsibility.</summary>
    Task<bool> NavigateToAsync(
        SubstrateViewModel viewModel,
        object? parameter = null);

    /// <summary>Attempts to revisit the most recent back entry and returns whether navigation succeeded.</summary>
    Task<bool> GoBackAsync();

    /// <summary>Attempts to revisit the most recent forward entry and returns whether navigation succeeded.</summary>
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

    /// <summary>Clears both histories while retaining the current entry.</summary>
    void ClearHistory();
}
