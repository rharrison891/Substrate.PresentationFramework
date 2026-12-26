using Substrate.Core.Overlays;

namespace Substrate.PresentationFramework.Overlays;

/// <summary>Tracks overlays by reference and dispatches presentation requests on the calling thread.</summary>
public sealed class OverlayService : IOverlayService
{
    private readonly List<IOverlayable> _overlays = [];

    /// <inheritdoc/>
    public IReadOnlyCollection<IOverlayable> Overlays =>
        _overlays.AsReadOnly();

    #region Events

    /// <inheritdoc/>
    public event EventHandler? OverlaysChanged;

    /// <inheritdoc/>
    public event EventHandler<ToastRequest>? ToastRequested;

    /// <inheritdoc/>
    public event EventHandler<InfoBarRequest>? InfoBarRequested;

    /// <inheritdoc/>
    public event EventHandler? InfoBarHideRequested;

    /// <inheritdoc/>
    public event EventHandler<DialogRequest>? DialogRequested;

    #endregion

    #region Registration

    /// <inheritdoc/>
    public bool Register(IOverlayable overlay)
    {
        ArgumentNullException.ThrowIfNull(overlay);

        if (_overlays.Any(item => ReferenceEquals(item, overlay)))
            return false;

        _overlays.Add(overlay);

        OnOverlaysChanged();

        return true;
    }

    /// <inheritdoc/>
    public bool Unregister(IOverlayable overlay)
    {
        ArgumentNullException.ThrowIfNull(overlay);

        var index = _overlays.FindIndex(
            item => ReferenceEquals(item, overlay));

        if (index < 0)
            return false;

        _overlays.RemoveAt(index);

        OnOverlaysChanged();

        return true;
    }

    private void OnOverlaysChanged()
    {
        OverlaysChanged?.Invoke(this, EventArgs.Empty);
    }

    #endregion

    #region Retrieval

    /// <inheritdoc/>
    public T? Get<T>()
        where T : class, IOverlayable
    {
        return _overlays.OfType<T>().FirstOrDefault();
    }

    /// <inheritdoc/>
    public IEnumerable<T> GetAll<T>()
        where T : class, IOverlayable
    {
        return _overlays.OfType<T>().ToArray();
    }

    #endregion

    #region Visibility

    /// <inheritdoc/>
    public bool Show<T>()
        where T : class, IOverlayable
    {
        if (Get<T>() is not { } overlay)
            return false;

        overlay.Show();

        return true;
    }

    /// <inheritdoc/>
    public bool Hide<T>()
        where T : class, IOverlayable
    {
        if (Get<T>() is not { } overlay)
            return false;

        overlay.Hide();

        return true;
    }

    /// <inheritdoc/>
    public bool Toggle<T>()
        where T : class, IOverlayable
    {
        if (Get<T>() is not { } overlay)
            return false;

        if (overlay.IsVisible)
            overlay.Hide();
        else
            overlay.Show();

        return true;
    }

    /// <inheritdoc/>
    public void HideAll()
    {
        foreach (var overlay in _overlays.ToArray())
            overlay.Hide();
    }

    #endregion

    #region Notifications

    /// <inheritdoc/>
    public void ShowToast(
        string message,
        NotificationSeverity severity = NotificationSeverity.Information,
        string title = "",
        TimeSpan? duration = null)
    {
        ToastRequested?.Invoke(
            this,
            new ToastRequest(message, severity, title, duration));
    }

    /// <inheritdoc/>
    public void ShowInfoBar(
        string message,
        NotificationSeverity severity = NotificationSeverity.Information,
        string title = "")
    {
        InfoBarRequested?.Invoke(
            this,
            new InfoBarRequest(message, severity, title));
    }

    /// <inheritdoc/>
    public void HideInfoBar()
    {
        InfoBarHideRequested?.Invoke(this, EventArgs.Empty);
    }
    #endregion

    #region Dialogs

    /// <inheritdoc/>
    public Task<DialogResult> ShowDialogAsync(
        string message,
        string title = "",
        DialogButtons buttons = DialogButtons.OK,
        NotificationSeverity severity = NotificationSeverity.None)
    {
        return RequestDialog(
            new DialogRequest(message, title, buttons, severity));
    }

    /// <inheritdoc/>
    public async Task<string?> ShowPromptAsync(
        string message,
        string title = "",
        string initialValue = "")
    {
        var request = new PromptRequest(
            message,
            title,
            initialValue);

        var result = await RequestDialog(request).ConfigureAwait(false);

        return result == DialogResult.OK
            ? request.Value
            : null;
    }

    private Task<DialogResult> RequestDialog(DialogRequest request)
    {
        var handler = DialogRequested;

        if (handler is null)
        {
            request.TryComplete(DialogResult.None);
            return request.Completion;
        }

        try
        {
            handler.Invoke(this, request);
        }
        catch (Exception exception)
        {
            request.TryFail(exception);
        }

        return request.Completion;
    }

    #endregion
}
