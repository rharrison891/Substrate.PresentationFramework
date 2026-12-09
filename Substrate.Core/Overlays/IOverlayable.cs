namespace Substrate.Core.Overlays;

public interface IOverlayable
{
    bool IsVisible { get; }

    event EventHandler? VisibilityChanged;

    void Show();

    void Hide();
}