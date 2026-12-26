using System.Windows.Media.Animation;

namespace Substrate.PresentationFramework.Animation;

/// <summary>Creates controllable WPF clocks using the current animation settings.</summary>
public static class AnimationFactory
{
    /// <summary>Gets the shared easing function.</summary>
    public static IEasingFunction DefaultEasing
        => AnimationSettings.DefaultEasing;

    /// <summary>Gets the shared animation duration.</summary>
    public static TimeSpan DefaultDuration
        => AnimationSettings.DefaultDuration;

    /// <summary>Indicates whether current settings permit animation.</summary>
    public static bool CanAnimate
        => AnimationSettings.CanAnimate;

    /// <summary>Creates a controllable clock for the timeline, or null when animations are disabled.</summary>
    public static AnimationClock? CreateAnimationClock(
        this AnimationTimeline animation)
    {
        return CanAnimate
            ? (AnimationClock)animation.CreateClock(true)
            : null;
    }

    /// <summary>Creates a clock targeting the specified value, or null when animations are disabled.</summary>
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
