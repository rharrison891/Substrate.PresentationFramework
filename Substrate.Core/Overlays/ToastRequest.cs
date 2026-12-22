namespace Substrate.Core.Overlays;

public sealed record ToastRequest(
    string Message,
    NotificationSeverity Severity,
    string Title,
    TimeSpan? Duration);