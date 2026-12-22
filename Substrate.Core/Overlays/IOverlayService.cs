namespace Substrate.Core.Overlays;

public interface IOverlayService
{
    IReadOnlyCollection<IOverlayable> Overlays { get; }

    event EventHandler? OverlaysChanged;

    bool Register(IOverlayable overlay);

    bool Unregister(IOverlayable overlay);

    T? Get<T>() where T : class, IOverlayable;

    IEnumerable<T> GetAll<T>() where T : class, IOverlayable;

    bool Show<T>() where T : class, IOverlayable;

    bool Hide<T>() where T : class, IOverlayable;

    bool Toggle<T>() where T : class, IOverlayable;

    void HideAll();

    event EventHandler<ToastRequest>? ToastRequested;

    void ShowToast(
        string message,
        NotificationSeverity severity = NotificationSeverity.Information,
        string title = "",
        TimeSpan? duration = null);
}
