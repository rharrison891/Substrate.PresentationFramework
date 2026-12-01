namespace Substrate.Core.Services;

/// <summary>
/// Provides optional asynchronous presentation of navigation transitions.
/// </summary>
public interface INavigationPresenter
{
    Task OnNavigatingAsync(
        NavigationEntry? source,
        NavigationEntry destination,
        NavigationMode mode);

    Task OnNavigatedAsync(
        NavigationEntry? source,
        NavigationEntry destination,
        NavigationMode mode);

    Task OnNavigationFailedAsync(
        NavigationEntry? source,
        NavigationEntry destination,
        NavigationMode mode);
}