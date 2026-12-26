namespace Substrate.Core.Overlays;

/// <summary>Carries a dialog and a single completion task shared by the caller and presenter.</summary>
public class DialogRequest(
    string message,
    string title,
    DialogButtons buttons,
    NotificationSeverity severity)
{
    private readonly TaskCompletionSource<DialogResult> _completion =
        new(TaskCreationOptions.RunContinuationsAsynchronously);

    /// <summary>Gets the body text.</summary>
    public string Message { get; } = message;

    /// <summary>Gets the dialog heading.</summary>
    public string Title { get; } = title;

    /// <summary>Gets the choices available to the user.</summary>
    public DialogButtons Buttons { get; } = buttons;

    /// <summary>Gets the visual emphasis of the message.</summary>
    public NotificationSeverity Severity { get; } = severity;

    /// <summary>Completes with the first result or faults with the first failure reported by the presenter.</summary>
    public Task<DialogResult> Completion => _completion.Task;

    /// <summary>Sets the result and returns false if the request has already ended.</summary>
    public bool TryComplete(DialogResult result)
    {
        return _completion.TrySetResult(result);
    }

    /// <summary>Faults the task and returns false if the request has already ended.</summary>
    public bool TryFail(Exception exception)
    {
        return _completion.TrySetException(exception);
    }
}
