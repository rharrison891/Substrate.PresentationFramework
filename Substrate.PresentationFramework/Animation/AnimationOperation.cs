using System.Windows.Media.Animation;

namespace Substrate.PresentationFramework.Animation;

internal sealed class AnimationOperation
{
    public AnimationClock Clock { get; }

    public TaskCompletionSource<object?> Completion { get; } =
        new(TaskCreationOptions.RunContinuationsAsynchronously);

    public EventHandler? CompletedHandler { get; set; }

    public CancellationTokenRegistration CancellationRegistration
    {
        get;
        set;
    }

    public Task Task => Completion.Task;

    public AnimationOperation(AnimationClock clock)
    {
        Clock = clock;
    }

    public void Cleanup()
    {
        if (CompletedHandler is not null)
        {
            Clock.Completed -= CompletedHandler;
            CompletedHandler = null;
        }

        CancellationRegistration.Dispose();
    }

    public void Complete()
    {
        Completion.TrySetResult(null);
    }

    public void Cancel(CancellationToken cancellationToken = default)
    {
        Completion.TrySetCanceled(cancellationToken);
    }

    public void Fail(Exception exception)
    {
        Completion.TrySetException(exception);
    }
}
