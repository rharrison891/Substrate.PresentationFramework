namespace Substrate.Core.Services;

public abstract class SubstrateViewModel : SubstrateObject
{
    #region Navigation Lifecycle

    public virtual Task<bool> CanNavigateFromAsync()
        => Task.FromResult(true);

    public virtual Task OnNavigatingFromAsync()
        => Task.CompletedTask;

    public virtual Task OnNavigatedFromAsync()
        => Task.CompletedTask;

    public virtual Task OnNavigatedToAsync(object? parameter)
        => Task.CompletedTask;

    #endregion
}
