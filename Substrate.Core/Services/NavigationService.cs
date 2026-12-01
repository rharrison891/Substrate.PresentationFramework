using System.Collections.ObjectModel;

namespace Substrate.Core.Services;

/// <summary>
/// Provides ViewModel-first navigation, lifecycle management
/// and navigation history.
/// </summary>
public class NavigationService : SubstrateObject, INavigationService
{
    #region Fields

    private readonly IViewModelFactory _viewModelFactory;

    private readonly ObservableCollection<NavigationEntry> _backHistory = new();

    private readonly ObservableCollection<NavigationEntry> _forwardHistory = new();

    private int _maxHistoryEntries = 50;

    #endregion

    #region Properties

    public SubstrateViewModel? CurrentViewModel
    {
        get => Get<SubstrateViewModel>();
        private set => Set(value);
    }

    public NavigationEntry? CurrentEntry
    {
        get => Get<NavigationEntry>();
        private set => Set(value);
    }

    public bool IsNavigating
    {
        get => Get<bool>();
        private set => Set(value);
    }

    public bool CanGoBack
    {
        get => Get<bool>();
        private set => Set(value);
    }

    public bool CanGoForward
    {
        get => Get<bool>();
        private set => Set(value);
    }

    public IReadOnlyList<NavigationEntry> BackHistory { get; }

    public IReadOnlyList<NavigationEntry> ForwardHistory { get; }

    /// <summary>
    /// Gets or sets the maximum number of entries retained
    /// in each navigation history collection.
    /// </summary>
    public int MaxHistoryEntries
    {
        get => _maxHistoryEntries;
        set
        {
            ArgumentOutOfRangeException.ThrowIfNegative(value);

            if (IsNavigating)
                throw new InvalidOperationException(
                    "Cannot modify history limits during navigation.");

            _maxHistoryEntries = value;

            TrimHistory();
            UpdateHistoryState();
        }
    }

    #endregion

    #region Constructors

    public NavigationService()
        : this(new DefaultViewModelFactory())
    {
    }

    public NavigationService(IViewModelFactory viewModelFactory)
    {
        ArgumentNullException.ThrowIfNull(viewModelFactory);

        _viewModelFactory = viewModelFactory;

        BackHistory =
            new ReadOnlyObservableCollection<NavigationEntry>(_backHistory);

        ForwardHistory =
            new ReadOnlyObservableCollection<NavigationEntry>(_forwardHistory);
    }

    #endregion

    #region New Navigation

    /// <summary>
    /// Navigates to a ViewModel resolved by the configured factory.
    /// </summary>
    public Task<bool> NavigateToAsync<T>(
        object? parameter = null)
        where T : SubstrateViewModel
    {
        return NavigateCoreAsync(
            NavigationMode.New,
            () => new NavigationEntry(
                _viewModelFactory.Create(typeof(T)),
                parameter));
    }

    /// <summary>
    /// Navigates to an existing ViewModel instance.
    /// </summary>
    public Task<bool> NavigateToAsync(
        SubstrateViewModel viewModel,
        object? parameter = null)
    {
        ArgumentNullException.ThrowIfNull(viewModel);

        return NavigateCoreAsync(
            NavigationMode.New,
            () => new NavigationEntry(viewModel, parameter));
    }

    #endregion

    #region History Navigation

    /// <summary>
    /// Navigates to the most recent entry in the back history.
    /// </summary>
    public Task<bool> GoBackAsync()
    {
        return NavigateCoreAsync(
            NavigationMode.Back,
            () => _backHistory.Count > 0
                ? _backHistory[^1]
                : null);
    }

    /// <summary>
    /// Navigates to the most recent entry in the forward history.
    /// </summary>
    public Task<bool> GoForwardAsync()
    {
        return NavigateCoreAsync(
            NavigationMode.Forward,
            () => _forwardHistory.Count > 0
                ? _forwardHistory[^1]
                : null);
    }

    /// <summary>
    /// Repeats the navigation lifecycle of the current entry
    /// without creating a new ViewModel or modifying history.
    /// </summary>
    public Task<bool> RefreshAsync()
    {
        return NavigateCoreAsync(
            NavigationMode.Refresh,
            () => CurrentEntry);
    }

    #endregion

    #region Replacement Navigation

    /// <summary>
    /// Replaces the current entry with a factory-resolved ViewModel
    /// without adding the previous entry to history.
    /// </summary>
    public Task<bool> ReplaceAsync<T>(
        object? parameter = null)
        where T : SubstrateViewModel
    {
        return NavigateCoreAsync(
            NavigationMode.Replace,
            () => new NavigationEntry(
                _viewModelFactory.Create(typeof(T)),
                parameter));
    }

    /// <summary>
    /// Replaces the current entry with an existing ViewModel instance.
    /// </summary>
    public Task<bool> ReplaceAsync(
        SubstrateViewModel viewModel,
        object? parameter = null)
    {
        ArgumentNullException.ThrowIfNull(viewModel);

        return NavigateCoreAsync(
            NavigationMode.Replace,
            () => new NavigationEntry(viewModel, parameter));
    }

    #endregion

    #region Navigation Pipeline

    private async Task<bool> NavigateCoreAsync(
        NavigationMode mode,
        Func<NavigationEntry?> factory)
    {
        if (IsNavigating)
            return false;

        if (!CanExecuteNavigation(mode))
            return false;

        IsNavigating = true;

        var previous = CurrentEntry;

        try
        {
            // Check whether the current ViewModel permits navigation.

            if (previous is not null)
            {
                if (!await previous.ViewModel.CanNavigateFromAsync())
                    return false;
            }

            // Resolve the destination only after the guard succeeds.

            var destination = factory();

            if (destination is null)
                return false;

            // Allow the outgoing ViewModel to prepare for navigation.

            if (previous is not null)
            {
                await previous.ViewModel.OnNavigatingFromAsync();
            }

            // Activate the destination and execute its lifecycle.

            try
            {
                SetCurrentEntry(destination);

                if (previous is not null)
                {
                    await previous.ViewModel.OnNavigatedFromAsync();
                }

                await destination.ViewModel.OnNavigatedToAsync(
                    destination.Parameter);
            }
            catch
            {
                // Restore the previous navigation state.
                // History has not yet been modified.

                SetCurrentEntry(previous);

                throw;
            }

            // Commit history only after the lifecycle succeeds.

            CommitHistory(mode, previous);

            return true;
        }
        finally
        {
            IsNavigating = false;
        }
    }

    /// <summary>
    /// Determines whether the requested navigation operation
    /// has an available destination.
    /// </summary>
    private bool CanExecuteNavigation(NavigationMode mode)
    {
        return mode switch
        {
            NavigationMode.New => true,

            NavigationMode.Replace => true,

            NavigationMode.Back => _backHistory.Count > 0,

            NavigationMode.Forward => _forwardHistory.Count > 0,

            NavigationMode.Refresh => CurrentEntry is not null,

            _ => throw new ArgumentOutOfRangeException(nameof(mode))
        };
    }

    /// <summary>
    /// Updates the current entry and its bindable ViewModel.
    /// </summary>
    private void SetCurrentEntry(NavigationEntry? entry)
    {
        CurrentEntry = entry;
        CurrentViewModel = entry?.ViewModel;
    }

    #endregion

    #region History Management

    /// <summary>
    /// Commits history changes following successful navigation.
    /// </summary>
    private void CommitHistory(
        NavigationMode mode,
        NavigationEntry? previous)
    {
        switch (mode)
        {
            case NavigationMode.New:

                if (previous is not null)
                    _backHistory.Add(previous);

                _forwardHistory.Clear();

                break;

            case NavigationMode.Back:

                _backHistory.RemoveAt(_backHistory.Count - 1);

                if (previous is not null)
                    _forwardHistory.Add(previous);

                break;

            case NavigationMode.Forward:

                _forwardHistory.RemoveAt(_forwardHistory.Count - 1);

                if (previous is not null)
                    _backHistory.Add(previous);

                break;

            case NavigationMode.Refresh:

                // Retain the current entry and both history collections.

                break;

            case NavigationMode.Replace:

                // Do not retain the replaced entry.
                // Replacement also abandons forward history.

                _forwardHistory.Clear();

                break;

            default:

                throw new ArgumentOutOfRangeException(nameof(mode));
        }

        TrimHistory();
        UpdateHistoryState();
    }

    /// <summary>
    /// Clears both navigation history collections while retaining
    /// the currently active ViewModel.
    /// </summary>
    public void ClearHistory()
    {
        if (IsNavigating)
        {
            throw new InvalidOperationException(
                "Cannot clear history during navigation.");
        }

        _backHistory.Clear();
        _forwardHistory.Clear();

        UpdateHistoryState();
    }

    /// <summary>
    /// Removes entries exceeding the configured history limit.
    /// </summary>
    private void TrimHistory()
    {
        while (_backHistory.Count > MaxHistoryEntries)
            _backHistory.RemoveAt(0);

        while (_forwardHistory.Count > MaxHistoryEntries)
            _forwardHistory.RemoveAt(0);
    }

    /// <summary>
    /// Updates observable navigation availability properties.
    /// </summary>
    private void UpdateHistoryState()
    {
        CanGoBack = _backHistory.Count > 0;
        CanGoForward = _forwardHistory.Count > 0;
    }

    #endregion
}