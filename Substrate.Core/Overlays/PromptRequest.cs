namespace Substrate.Core.Overlays;

/// <summary>Requests text input with OK and Cancel choices.</summary>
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
    /// <summary>Gets the text initially displayed in the editor.</summary>
    public string InitialValue { get; } = initialValue;

    /// <summary>Gets or sets the response supplied by the presenter before completion.</summary>
    public string? Value { get; set; }
}
