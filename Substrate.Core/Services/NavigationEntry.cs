namespace Substrate.Core.Services;

/// <summary>
/// Represents an entry in the navigation history.
/// </summary>
public sealed class NavigationEntry
{
    public SubstrateViewModel ViewModel { get; }

    public object? Parameter { get; }

    public Type ViewModelType => ViewModel.GetType();

    public DateTimeOffset CreatedAt { get; } = DateTimeOffset.UtcNow;

    public NavigationEntry(
        SubstrateViewModel viewModel,
        object? parameter = null)
    {
        ArgumentNullException.ThrowIfNull(viewModel);

        ViewModel = viewModel;
        Parameter = parameter;
    }
}
