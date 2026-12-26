namespace Substrate.Core.Services;

/// <summary>
/// Represents an entry in the navigation history.
/// </summary>
public sealed class NavigationEntry
{
    /// <summary>Gets the instance retained for return visits.</summary>
    public SubstrateViewModel ViewModel { get; }

    /// <summary>Gets the value passed to the destination on each visit.</summary>
    public object? Parameter { get; }

    /// <summary>Gets the runtime type of the retained instance.</summary>
    public Type ViewModelType => ViewModel.GetType();

    /// <summary>Gets the UTC time when this entry was created.</summary>
    public DateTimeOffset CreatedAt { get; } = DateTimeOffset.UtcNow;

    /// <summary>Captures a destination instance and its optional navigation parameter.</summary>
    public NavigationEntry(
        SubstrateViewModel viewModel,
        object? parameter = null)
    {
        ArgumentNullException.ThrowIfNull(viewModel);

        ViewModel = viewModel;
        Parameter = parameter;
    }
}
