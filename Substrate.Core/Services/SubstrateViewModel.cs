namespace Substrate.Core.Services;

/// <summary>Observable destination with optional asynchronous navigation callbacks.</summary>
public abstract class SubstrateViewModel : SubstrateObject
{
    /// <summary>Returns whether navigation may proceed. A veto prevents destination resolution.</summary>
    public virtual Task<bool> CanNavigateFromAsync()
        => Task.FromResult(true);

    /// <summary>Runs as navigation starts to leave this view model.</summary>
    public virtual Task OnNavigatingFromAsync()
        => Task.CompletedTask;

    /// <summary>Runs after navigation leaves this view model.</summary>
    public virtual Task OnNavigatedFromAsync()
        => Task.CompletedTask;

    /// <summary>Receives the entry parameter when navigating, revisiting or refreshing this model.</summary>
    public virtual Task OnNavigatedToAsync(object? parameter)
        => Task.CompletedTask;
}
