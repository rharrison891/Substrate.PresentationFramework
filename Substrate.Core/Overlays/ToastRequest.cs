namespace Substrate.Core.Overlays;

/// <summary>Describes a temporary notification. A null duration selects the host default.</summary>
/// <param name="Message">Body text of the notification.</param>
/// <param name="Severity">Visual emphasis of the notification.</param>
/// <param name="Title">Heading displayed with the message.</param>
/// <param name="Duration">Requested lifetime, or null to use the host default.</param>
public sealed record ToastRequest(
    string Message,
    NotificationSeverity Severity,
    string Title,
    TimeSpan? Duration);
