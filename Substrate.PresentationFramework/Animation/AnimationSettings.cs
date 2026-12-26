using System.Windows;
using System.Windows.Media.Animation;

namespace Substrate.PresentationFramework.Animation;

/// <summary>Controls animation defaults across the application.</summary>
public static class AnimationSettings
{
    /// <summary>Gets or sets the default duration, initially 200 milliseconds.</summary>
    public static TimeSpan DefaultDuration { get; set; }
        = TimeSpan.FromMilliseconds(200);

    /// <summary>Enables animations at the application level.</summary>
    public static bool IsEnabled { get; set; } = true;

    /// <summary>Determines whether Windows client area animation preferences are honoured.</summary>
    public static bool RespectSystemSettings { get; set; } = true;

    /// <summary>Gets or sets the easing function used when none is specified.</summary>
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

    /// <summary>Indicates whether both application and applicable system settings permit animation.</summary>
    public static bool CanAnimate =>
        IsEnabled &&
        (!RespectSystemSettings || SystemParameters.ClientAreaAnimation);
}
