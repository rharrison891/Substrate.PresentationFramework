namespace Substrate.Core.Overlays;

public sealed class PromptRequest(
    string message,
    string title,
    string initialValue)
    : DialogRequest(
        message,
        title,
        DialogButtons.OKCancel,
        NotificationSeverity.None)
{
    public string InitialValue { get; } = initialValue;

    public string? Value { get; set; }
}