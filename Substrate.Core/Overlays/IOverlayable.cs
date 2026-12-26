namespace Substrate.Core.Overlays;

/// <summary>Provides visibility control for an overlay.</summary>
public interface IOverlayable
{
    /// <summary>Indicates whether the overlay is visible.</summary>
    bool IsVisible { get; }

    /// <summary>Occurs when the visibility of the overlay changes.</summary>
    event EventHandler? VisibilityChanged;

    /// <summary>Makes the overlay visible.</summary>
    void Show();

    /// <summary>Dismisses the overlay.</summary>
    void Hide();
}
