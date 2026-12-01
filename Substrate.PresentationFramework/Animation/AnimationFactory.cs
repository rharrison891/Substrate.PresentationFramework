using System.Windows.Media.Animation;

namespace Substrate.PresentationFramework.Animation;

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
