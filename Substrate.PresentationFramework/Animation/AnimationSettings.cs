using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace Substrate.PresentationFramework.Animation;

public static class AnimationSettings
{
    public static TimeSpan DefaultDuration { get; set; }
        = TimeSpan.FromMilliseconds(200);

    public static bool IsEnabled { get; set; } = true;

    public static bool RespectSystemSettings { get; set; } = true;

    public static IEasingFunction DefaultEasing { get; set; }
        = CreateDefaultEasing();

    private static IEasingFunction CreateDefaultEasing()
    {
        var easing = new QuarticEase
        {
            EasingMode = EasingMode.EaseOut
        };

        easing.Freeze();

        return easing;
    }

    public static bool CanAnimate =>
        IsEnabled &&
        (!RespectSystemSettings || SystemParameters.ClientAreaAnimation);
}

public static class AnimationFactory
{
    public static IEasingFunction DefaultEasing
        => AnimationSettings.DefaultEasing;

    public static TimeSpan DefaultDuration
        => AnimationSettings.DefaultDuration;

    public static bool CanAnimate
        => AnimationSettings.CanAnimate;

    public static AnimationClock? CreateAnimationClock(
        this AnimationTimeline animation)
    {
        return CanAnimate
            ? (AnimationClock)animation.CreateClock(true)
            : null;
    }

    public static AnimationClock? CreateDoubleAnimationClock(
        double to,
        double? from = null,
        TimeSpan? duration = null,
        IEasingFunction? easing = null)
    {
        if (!CanAnimate)
            return null;

        return new DoubleAnimation
        {
            From = from,
            To = to,
            Duration = duration ?? DefaultDuration,
            EasingFunction = easing ?? DefaultEasing,
            FillBehavior = FillBehavior.HoldEnd
        }.CreateAnimationClock();

    }
}

/// <summary>
/// Provides awaitable execution and lifecycle management
/// for WPF dependency property animations.
/// </summary>
public static class AnimationRunner
{
    #region Fields

    private static readonly ConditionalWeakTable<
        DependencyObject,
        Dictionary<DependencyProperty, AnimationOperation>>
        _activeAnimations = new();

    #endregion

    #region Public Methods

    /// <summary>
    /// Animates a double-valued dependency property.
    /// Existing animations managed by this runner on the same
    /// property are superseded.
    /// </summary>
    public static Task AnimateAsync(
        this DependencyObject? target,
        DependencyProperty property,
        double to,
        double? from = null,
        TimeSpan? duration = null,
        IEasingFunction? easing = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(property);

        if (target is not IAnimatable animatable)
        {
            throw new InvalidOperationException(
                "Target must implement IAnimatable.");
        }

        if (property.PropertyType != typeof(double))
        {
            throw new ArgumentException(
                "The dependency property must be of type double.",
                nameof(property));
        }

        if (cancellationToken.IsCancellationRequested)
            return Task.FromCanceled(cancellationToken);

        // All WPF property and animation operations must execute
        // on the target's owning dispatcher.

        if (!target.Dispatcher.CheckAccess())
        {
            return target.Dispatcher.InvokeAsync(
                () => AnimateAsync(
                    target,
                    property,
                    to,
                    from,
                    duration,
                    easing,
                    cancellationToken),
                DispatcherPriority.Normal,
                cancellationToken).Task.Unwrap();
        }

        return AnimateCoreAsync(
            target,
            animatable,
            property,
            to,
            from,
            duration,
            easing,
            cancellationToken);
    }

    #endregion

    #region Animation Execution

    private static Task AnimateCoreAsync(
        DependencyObject target,
        IAnimatable animatable,
        DependencyProperty property,
        double to,
        double? from,
        TimeSpan? duration,
        IEasingFunction? easing,
        CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
            return Task.FromCanceled(cancellationToken);

        // Capture the effective value before removing any
        // existing animation.

        var currentValue = (double)target.GetValue(property);
        var startingValue = from ?? currentValue;

        var animation = AnimationFactory.CreateDoubleAnimationClock(
            to,
            startingValue,
            duration,
            easing);

        // Supersede any operation currently owning this property.

        SupersedeExistingAnimation(target, property);

        // Disabled animations still apply their destination value.

        if (animation is null)
        {
            animatable.ApplyAnimationClock(property, null);
            target.SetCurrentValue(property, to);

            return Task.CompletedTask;
        }

        var operations = _activeAnimations.GetOrCreateValue(target);

        var operation = new AnimationOperation(animation);

        operation.CompletedHandler = (_, _) =>
            CompleteAnimation(
                target,
                animatable,
                property,
                operation,
                to);

        animation.Completed += operation.CompletedHandler;

        operations[property] = operation;

        try
        {
            animatable.ApplyAnimationClock(
                property,
                animation,
                HandoffBehavior.SnapshotAndReplace);

            if (cancellationToken.CanBeCanceled)
            {
                operation.CancellationRegistration =
                    cancellationToken.Register(() =>
                    {
                        // Always queue cancellation onto the dispatcher.
                        // Cancellation may originate from another thread.

                        target.Dispatcher.BeginInvoke(
                            DispatcherPriority.Normal,
                            new Action(() =>
                            {
                                CancelAnimation(
                                    target,
                                    animatable,
                                    property,
                                    operation,
                                    cancellationToken);
                            }));
                    });
            }
        }
        catch (Exception exception)
        {
            FailAnimation(
                target,
                animatable,
                property,
                operation,
                exception);
        }

        return operation.Task;
    }

    #endregion

    #region Completion

    private static void CompleteAnimation(
        DependencyObject target,
        IAnimatable animatable,
        DependencyProperty property,
        AnimationOperation operation,
        double destinationValue)
    {
        if (!OwnsProperty(target, property, operation))
            return;

        ReleaseOwnership(target, property, operation);

        try
        {
            operation.Cleanup();

            // Remove the clock before committing the destination.
            // This ordering is required to preserve the final value.

            animatable.ApplyAnimationClock(property, null);

            target.SetCurrentValue(property, destinationValue);

            operation.Complete();
        }
        catch (Exception exception)
        {
            operation.Fail(exception);
        }
    }

    #endregion

    #region Cancellation

    private static void SupersedeExistingAnimation(
        DependencyObject target,
        DependencyProperty property)
    {
        if (!_activeAnimations.TryGetValue(
                target, out var operations))
            return;

        if (!operations.TryGetValue(property, out var operation))
            return;

        ReleaseOwnership(target, property, operation);

        operation.Cleanup();
        operation.Cancel();
    }

    private static void CancelAnimation(
        DependencyObject target,
        IAnimatable animatable,
        DependencyProperty property,
        AnimationOperation operation,
        CancellationToken cancellationToken = default)
    {
        if (!OwnsProperty(target, property, operation))
            return;

        ReleaseOwnership(target, property, operation);

        try
        {
            // Preserve the current animated value so cancellation
            // does not cause the property to jump.

            var currentValue = target.GetValue(property);

            operation.Cleanup();

            animatable.ApplyAnimationClock(property, null);

            target.SetCurrentValue(property, currentValue);

            operation.Cancel(cancellationToken);
        }
        catch (Exception exception)
        {
            operation.Fail(exception);
        }
    }

    #endregion

    #region Failure Handling

    private static void FailAnimation(
        DependencyObject target,
        IAnimatable animatable,
        DependencyProperty property,
        AnimationOperation operation,
        Exception exception)
    {
        if (OwnsProperty(target, property, operation))
        {
            ReleaseOwnership(target, property, operation);

            try
            {
                operation.Cleanup();

                animatable.ApplyAnimationClock(property, null);
            }
            catch (Exception cleanupException)
            {
                exception = new AggregateException(
                    exception,
                    cleanupException);
            }
        }

        operation.Fail(exception);
    }

    #endregion

    #region Animation Ownership

    private static bool OwnsProperty(
        DependencyObject target,
        DependencyProperty property,
        AnimationOperation operation)
    {
        return _activeAnimations.TryGetValue(
                   target, out var operations)
               && operations.TryGetValue(
                   property, out var current)
               && ReferenceEquals(current, operation);
    }

    private static void ReleaseOwnership(
        DependencyObject target,
        DependencyProperty property,
        AnimationOperation operation)
    {
        if (!_activeAnimations.TryGetValue(
                target, out var operations))
        {
            return;
        }

        if (!operations.TryGetValue(property, out var current))
            return;

        if (!ReferenceEquals(current, operation))
            return;

        operations.Remove(property);

        if (operations.Count == 0)
            _activeAnimations.Remove(target);
    }

    #endregion
}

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