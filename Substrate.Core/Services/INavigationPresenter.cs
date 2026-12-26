namespace Substrate.Core.Services;

/// <summary>
/// Provides optional asynchronous presentation of navigation transitions.
/// </summary>
public interface INavigationPresenter
{
    /// <summary>Prepares the presentation before the destination becomes current.</summary>
    Task OnNavigatingAsync(
        NavigationEntry? source,
        NavigationEntry destination,
        NavigationMode mode);

    /// <summary>Presents the destination after navigation.</summary>
    Task OnNavigatedAsync(
        NavigationEntry? source,
        NavigationEntry destination,
        NavigationMode mode);

    /// <summary>Handles presentation cleanup when navigation fails.</summary>
    Task OnNavigationFailedAsync(
        NavigationEntry? source,
        NavigationEntry destination,
        NavigationMode mode);
}
