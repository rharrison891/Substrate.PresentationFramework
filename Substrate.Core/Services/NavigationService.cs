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

    private INavigationPresenter? _presenter;

    #endregion

    #region Properties

    /// <inheritdoc/>
    public SubstrateViewModel? CurrentViewModel
    {
        get => Get<SubstrateViewModel>();
        // Navigation entries identify instances even if two models compare equal.
        private set => SetCore<SubstrateViewModel?>(value, nameof(CurrentViewModel), ReferenceEqualityComparer.Instance);
    }

    /// <inheritdoc/>
    public NavigationEntry? CurrentEntry
    {
        get => Get<NavigationEntry>();
        private set => Set(value);
    }

    /// <inheritdoc/>
    public bool IsNavigating
    {
        get => Get<bool>();
        private set => Set(value);
    }

    /// <inheritdoc/>
    public bool CanGoBack
    {
        get => Get<bool>();
        private set => Set(value);
    }

    /// <inheritdoc/>
    public bool CanGoForward
    {
        get => Get<bool>();
        private set => Set(value);
    }

    /// <inheritdoc/>
    public IReadOnlyList<NavigationEntry> BackHistory { get; }

    /// <inheritdoc/>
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

    /// <summary>Creates a navigator using the default view model factory.</summary>
    public NavigationService()
        : this(new DefaultViewModelFactory())
    {
    }

    /// <summary>Creates a navigator using the supplied destination factory.</summary>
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
        var presenter = _presenter;

        try
        {
            // Check whether the current ViewModel permits navigation.
            if (previous is not null)
            {
                if (!await previous.ViewModel.CanNavigateFromAsync())
                    return false;
            }

            // Resolve the destination.
            var destination = factory();

            if (destination is null)
                return false;

            // Allow the current ViewModel to prepare for navigation.
            if (previous is not null)
                await previous.ViewModel.OnNavigatingFromAsync();

            var presentationStarted = false;

            try
            {
                // Animate the outgoing presentation.
                if (IsPresenterAttached(presenter))
                {
                    presentationStarted = true;

                    await presenter!.OnNavigatingAsync(
                        previous,
                        destination,
                        mode);
                }

                // Update the current navigation entry.
                SetCurrentEntry(destination);

                // Complete the outgoing ViewModel lifecycle.
                if (previous is not null)
                    await previous.ViewModel.OnNavigatedFromAsync();

                // Initialize the incoming ViewModel.
                await destination.ViewModel.OnNavigatedToAsync(
                    destination.Parameter);

                // Animate the incoming presentation.
                if (IsPresenterAttached(presenter))
                {
                    presentationStarted = true;

                    await presenter!.OnNavigatedAsync(
                        previous,
                        destination,
                        mode);
                }
            }
            catch (Exception navigationException)
            {
                // Restore the previous navigation state.
                SetCurrentEntry(previous);

                // Restore the previous visual presentation.
                if (presentationStarted && IsPresenterAttached(presenter))
                {
                    try
                    {
                        await presenter!.OnNavigationFailedAsync(
                            previous,
                            destination,
                            mode);
                    }
                    catch (Exception presentationException)
                    {
                        throw new AggregateException(
                            "Navigation and presentation recovery failed.",
                            navigationException,
                            presentationException);
                    }
                }

                throw;
            }

            // Only modify history after successful navigation
            // and presentation.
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

    #region Presentation

    /// <inheritdoc/>
    public INavigationPresenter? Presenter => _presenter;

    /// <summary>
    /// Attaches a presenter to participate in the navigation lifecycle.
    /// </summary>
    /// <param name="presenter">The presenter to attach.</param>
    /// <exception cref="InvalidOperationException">
    /// Thrown when a different presenter is already attached.
    /// </exception>
    public void AttachPresenter(INavigationPresenter presenter)
    {
        ArgumentNullException.ThrowIfNull(presenter);

        if (ReferenceEquals(_presenter, presenter))
            return;

        if (_presenter is not null)
            throw new InvalidOperationException(
                "A navigation presenter is already attached.");

        _presenter = presenter;
    }

    /// <summary>
    /// Detaches the specified presenter from the navigation lifecycle.
    /// </summary>
    /// <param name="presenter">The presenter to detach.</param>
    public void DetachPresenter(INavigationPresenter presenter)
    {
        ArgumentNullException.ThrowIfNull(presenter);

        if (ReferenceEquals(_presenter, presenter))
            _presenter = null;
    }

    /// <summary>
    /// Determines whether the specified presenter is still attached
    /// to this navigation service.
    /// </summary>
    private bool IsPresenterAttached(INavigationPresenter? presenter)
    {
        return presenter is not null &&
               ReferenceEquals(_presenter, presenter);
    }

    #endregion
}
