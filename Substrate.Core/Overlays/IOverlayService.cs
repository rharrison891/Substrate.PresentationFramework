namespace Substrate.Core.Overlays;

/// <summary>Coordinates registered overlays and routes notification and dialog requests to presenters.</summary>
public interface IOverlayService
{
    /// <summary>Gets the registered overlays in registration order.</summary>
    IReadOnlyCollection<IOverlayable> Overlays { get; }

    /// <summary>Occurs after an overlay is added or removed.</summary>
    event EventHandler? OverlaysChanged;

    /// <summary>Occurs when a temporary notification is requested.</summary>
    event EventHandler<ToastRequest>? ToastRequested;

    /// <summary>Occurs when a message should appear in the information bar.</summary>
    event EventHandler<InfoBarRequest>? InfoBarRequested;

    /// <summary>Occurs when the current information bar should close.</summary>
    event EventHandler? InfoBarHideRequested;

    /// <summary>Occurs for dialogs and prompts. The presenter must complete or fail the request.</summary>
    event EventHandler<DialogRequest>? DialogRequested;

    /// <summary>Adds an instance and returns false if the same instance is already registered.</summary>
    bool Register(IOverlayable overlay);

    /// <summary>Removes an instance and returns false if it was absent.</summary>
    bool Unregister(IOverlayable overlay);

    /// <summary>Returns the first matching overlay or null.</summary>
    T? Get<T>() where T : class, IOverlayable;

    /// <summary>Returns a snapshot of all matching overlays.</summary>
    IEnumerable<T> GetAll<T>() where T : class, IOverlayable;

    /// <summary>Shows the first matching overlay and returns whether one was found.</summary>
    bool Show<T>() where T : class, IOverlayable;

    /// <summary>Hides the first matching overlay and returns whether one was found.</summary>
    bool Hide<T>() where T : class, IOverlayable;

    /// <summary>Reverses the visibility of the first matching overlay and returns whether one was found.</summary>
    bool Toggle<T>() where T : class, IOverlayable;

    /// <summary>Hides all registered overlays without unregistering them.</summary>
    void HideAll();

    /// <summary>Requests a temporary notification. A null duration uses the host default.</summary>
    void ShowToast(
        string message,
        NotificationSeverity severity = NotificationSeverity.Information,
        string title = "",
        TimeSpan? duration = null);

    /// <summary>Requests an information bar that remains open until dismissed.</summary>
    void ShowInfoBar(
        string message,
        NotificationSeverity severity = NotificationSeverity.Information,
        string title = "");

    /// <summary>Requests dismissal of the information bar.</summary>
    void HideInfoBar();

    /// <summary>Returns the selected result, or <see cref="DialogResult.None"/> when no presenter is listening.</summary>
    /// <remarks>The window presenter declines concurrent requests with None and cancels on close or template replacement.</remarks>
    Task<DialogResult> ShowDialogAsync(
        string message,
        string title = "",
        DialogButtons buttons = DialogButtons.OK,
        NotificationSeverity severity = NotificationSeverity.None);

    /// <summary>Returns the submitted text on OK, or null on cancellation or when no presenter is listening.</summary>
    Task<string?> ShowPromptAsync(
        string message,
        string title = "",
        string initialValue = "");
}
