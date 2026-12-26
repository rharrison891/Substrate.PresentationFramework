namespace Substrate.Core.Overlays;

public sealed record InfoBarRequest(
    string Message,
    NotificationSeverity Severity,
    string Title);