namespace Substrate.Core.Services;

/// <summary>Observable destination with optional asynchronous navigation callbacks.</summary>
public abstract class SubstrateViewModel : SubstrateObject
{
    #region Navigation Lifecycle

    /// <summary>Return false to retain the current entry before the destination is resolved.</summary>
    public virtual Task<bool> CanNavigateFromAsync()
        => Task.FromResult(true);

    public virtual Task OnNavigatingFromAsync()
        => Task.CompletedTask;

    public virtual Task OnNavigatedFromAsync()
        => Task.CompletedTask;

    /// <summary>Receives the entry parameter when navigating, revisiting or refreshing this model.</summary>
    public virtual Task OnNavigatedToAsync(object? parameter)
        => Task.CompletedTask;

    #endregion
}
