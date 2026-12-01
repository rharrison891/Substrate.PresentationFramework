namespace Substrate.Core.Services;

public class NavigationService : SubstrateObject, INavigationService
{
    #region Fields

    private readonly IViewModelFactory _viewModelFactory;

    #endregion

    #region Properties

    public SubstrateViewModel? CurrentViewModel
    {
        get => Get<SubstrateViewModel>();
        private set => Set(value);
    }

    public bool IsNavigating
    {
        get => Get<bool>();
        private set => Set(value);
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
    }

    #endregion

    #region Navigation

    public Task<bool> NavigateToAsync<T>(
        object? parameter = null)
        where T : SubstrateViewModel
    {
        return NavigateCoreAsync(
            () => _viewModelFactory.Create(typeof(T)),
            parameter);
    }

    public Task<bool> NavigateToAsync(
        SubstrateViewModel viewModel,
        object? parameter = null)
    {
        ArgumentNullException.ThrowIfNull(viewModel);

        return NavigateCoreAsync(
            () => viewModel,
            parameter);
    }

    private async Task<bool> NavigateCoreAsync(
        Func<SubstrateViewModel> factory,
        object? parameter)
    {
        if (IsNavigating)
            return false;

        IsNavigating = true;

        try
        {
            var previous = CurrentViewModel;

            if (previous is not null)
            {
                if (!await previous.CanNavigateFromAsync())
                    return false;
            }

            var destination = factory();

            if (previous is not null)
                await previous.OnNavigatingFromAsync();

            CurrentViewModel = destination;

            if (previous is not null)
                await previous.OnNavigatedFromAsync();

            await destination.OnNavigatedToAsync(parameter);

            return true;
        }
        finally
        {
            IsNavigating = false;
        }
    }

    #endregion
}