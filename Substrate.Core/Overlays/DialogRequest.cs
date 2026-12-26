namespace Substrate.Core.Overlays;

public class DialogRequest(
    string message,
    string title,
    DialogButtons buttons,
    NotificationSeverity severity)
{
    private readonly TaskCompletionSource<DialogResult> _completion =
        new(TaskCreationOptions.RunContinuationsAsynchronously);

    public string Message { get; } = message;
    public string Title { get; } = title;
    public DialogButtons Buttons { get; } = buttons;
    public NotificationSeverity Severity { get; } = severity;

    public Task<DialogResult> Completion => _completion.Task;

    public bool TryComplete(DialogResult result)
    {
        return _completion.TrySetResult(result);
    }

    public bool TryFail(Exception exception)
    {
        return _completion.TrySetException(exception);
    }
}