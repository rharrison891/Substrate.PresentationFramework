namespace Substrate.Core.Overlays;

/// <summary>Supplies the message, emphasis and heading for an information bar.</summary>
/// <param name="Message">Body text of the notification.</param>
/// <param name="Severity">Visual emphasis of the notification.</param>
/// <param name="Title">Heading displayed with the message.</param>
public sealed record InfoBarRequest(
    string Message,
    NotificationSeverity Severity,
    string Title);
