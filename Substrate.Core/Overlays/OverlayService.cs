using Substrate.Core.Overlays;

namespace Substrate.PresentationFramework.Overlays;

public sealed class OverlayService : IOverlayService
{
    #region Fields

    private readonly List<IOverlayable> _overlays = [];

    #endregion

    #region Properties

    public IReadOnlyCollection<IOverlayable> Overlays =>
        _overlays.AsReadOnly();

    #endregion

    #region Events

    public event EventHandler? OverlaysChanged;
    public event EventHandler<ToastRequest>? ToastRequested;

    #endregion

    #region Registration

    public bool Register(IOverlayable overlay)
    {
        ArgumentNullException.ThrowIfNull(overlay);

        if (_overlays.Any(item => ReferenceEquals(item, overlay)))
            return false;

        _overlays.Add(overlay);

        OnOverlaysChanged();

        return true;
    }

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

    #endregion

    #region Retrieval

    public T? Get<T>()
        where T : class, IOverlayable
    {
        return _overlays.OfType<T>().FirstOrDefault();
    }

    public IEnumerable<T> GetAll<T>()
        where T : class, IOverlayable
    {
        return _overlays.OfType<T>().ToArray();
    }

    #endregion

    #region Visibility

    public bool Show<T>()
        where T : class, IOverlayable
    {
        if (Get<T>() is not { } overlay)
            return false;

        overlay.Show();

        return true;
    }

    public bool Hide<T>()
        where T : class, IOverlayable
    {
        if (Get<T>() is not { } overlay)
            return false;

        overlay.Hide();

        return true;
    }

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

    public void HideAll()
    {
        foreach (var overlay in _overlays.ToArray())
            overlay.Hide();
    }

    #endregion

    #region Event Invocation

    private void OnOverlaysChanged()
    {
        OverlaysChanged?.Invoke(this, EventArgs.Empty);
    }

    #endregion

    #region Notifications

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

    #endregion
}
