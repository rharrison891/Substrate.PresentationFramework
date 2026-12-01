using System.Windows;
using System.Windows.Media.Animation;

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
