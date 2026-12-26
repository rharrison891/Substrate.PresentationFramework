using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Substrate.PresentationFramework.Animation;

/// <summary>Provides awaitable animations for WPF elements.</summary>
public static class AnimationExtensions
{
    #region Opacity

    /// <summary>
    /// Animates the opacity of an element.
    /// </summary>
    public static Task FadeAsync(
        this UIElement element,
        double opacity,
        TimeSpan? duration = null,
        IEasingFunction? easing = null,
        CancellationToken cancellationToken = default)
    {
        return element.AnimateAsync(
            UIElement.OpacityProperty,
            opacity,
            duration: duration,
            easing: easing,
            cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Fades an element to full opacity.
    /// </summary>
    public static Task FadeInAsync(
        this UIElement element,
        TimeSpan? duration = null,
        IEasingFunction? easing = null,
        CancellationToken cancellationToken = default)
    {
        return element.FadeAsync(
            1, duration, easing, cancellationToken);
    }

    /// <summary>
    /// Fades an element to zero opacity.
    /// </summary>
    public static Task FadeOutAsync(
        this UIElement element,
        TimeSpan? duration = null,
        IEasingFunction? easing = null,
        CancellationToken cancellationToken = default)
    {
        return element.FadeAsync(
            0, duration, easing, cancellationToken);
    }

    #endregion

    #region Translation

    /// <summary>
    /// Animates the horizontal and vertical translation of an element.
    /// </summary>
    public static Task TranslateAsync(
        this UIElement element,
        double x,
        double y,
        TimeSpan? duration = null,
        IEasingFunction? easing = null,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var transform = GetTransform<TranslateTransform>(element);

        return Task.WhenAll(
            transform.AnimateAsync(
                TranslateTransform.XProperty,
                x,
                duration: duration,
                easing: easing,
                cancellationToken: cancellationToken),

            transform.AnimateAsync(
                TranslateTransform.YProperty,
                y,
                duration: duration,
                easing: easing,
                cancellationToken: cancellationToken));
    }

    /// <summary>
    /// Animates the horizontal translation of an element.
    /// </summary>
    public static Task TranslateXAsync(
        this UIElement element,
        double x,
        TimeSpan? duration = null,
        IEasingFunction? easing = null,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return GetTransform<TranslateTransform>(element)
            .AnimateAsync(
                TranslateTransform.XProperty,
                x,
                duration: duration,
                easing: easing,
                cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Animates the vertical translation of an element.
    /// </summary>
    public static Task TranslateYAsync(
        this UIElement element,
        double y,
        TimeSpan? duration = null,
        IEasingFunction? easing = null,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return GetTransform<TranslateTransform>(element)
            .AnimateAsync(
                TranslateTransform.YProperty,
                y,
                duration: duration,
                easing: easing,
                cancellationToken: cancellationToken);
    }

    #endregion

    #region Scaling

    /// <summary>
    /// Animates the horizontal and vertical scale of an element.
    /// </summary>
    public static Task ScaleAsync(
        this UIElement element,
        double scaleX,
        double scaleY,
        TimeSpan? duration = null,
        IEasingFunction? easing = null,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var transform = GetTransform<ScaleTransform>(element);

        return Task.WhenAll(
            transform.AnimateAsync(
                ScaleTransform.ScaleXProperty,
                scaleX,
                duration: duration,
                easing: easing,
                cancellationToken: cancellationToken),

            transform.AnimateAsync(
                ScaleTransform.ScaleYProperty,
                scaleY,
                duration: duration,
                easing: easing,
                cancellationToken: cancellationToken));
    }

    /// <summary>
    /// Animates the uniform scale of an element.
    /// </summary>
    public static Task ScaleAsync(
        this UIElement element,
        double scale,
        TimeSpan? duration = null,
        IEasingFunction? easing = null,
        CancellationToken cancellationToken = default)
    {
        return element.ScaleAsync(
            scale,
            scale,
            duration,
            easing,
            cancellationToken);
    }

    /// <summary>
    /// Animates an element to its normal scale.
    /// </summary>
    public static Task ResetScaleAsync(
        this UIElement element,
        TimeSpan? duration = null,
        IEasingFunction? easing = null,
        CancellationToken cancellationToken = default)
    {
        return element.ScaleAsync(
            1, duration, easing, cancellationToken);
    }

    #endregion

    #region Rotation

    /// <summary>
    /// Animates the rotation of an element to an absolute angle.
    /// </summary>
    public static Task RotateAsync(
        this UIElement element,
        double angle,
        TimeSpan? duration = null,
        IEasingFunction? easing = null,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return GetTransform<RotateTransform>(element)
            .AnimateAsync(
                RotateTransform.AngleProperty,
                angle,
                duration: duration,
                easing: easing,
                cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Rotates an element relative to its current angle.
    /// </summary>
    public static Task RotateByAsync(
        this UIElement element,
        double angle,
        TimeSpan? duration = null,
        IEasingFunction? easing = null,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var transform = GetTransform<RotateTransform>(element);

        return transform.AnimateAsync(
            RotateTransform.AngleProperty,
            transform.Angle + angle,
            duration: duration,
            easing: easing,
            cancellationToken: cancellationToken);
    }

    #endregion

    #region Dimensions

    /// <summary>
    /// Animates the width of an element.
    /// Supports an initial automatic width.
    /// </summary>
    public static Task WidthAsync(
        this FrameworkElement element,
        double width,
        TimeSpan? duration = null,
        IEasingFunction? easing = null,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var from = double.IsNaN(element.Width)
            ? element.ActualWidth
            : element.Width;

        return element.AnimateAsync(
            FrameworkElement.WidthProperty,
            width,
            from: from,
            duration: duration,
            easing: easing,
            cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Animates the height of an element.
    /// Supports an initial automatic height.
    /// </summary>
    public static Task HeightAsync(
        this FrameworkElement element,
        double height,
        TimeSpan? duration = null,
        IEasingFunction? easing = null,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var from = double.IsNaN(element.Height)
            ? element.ActualHeight
            : element.Height;

        return element.AnimateAsync(
            FrameworkElement.HeightProperty,
            height,
            from: from,
            duration: duration,
            easing: easing,
            cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Animates the width and height of an element simultaneously.
    /// </summary>
    public static Task ResizeAsync(
        this FrameworkElement element,
        double width,
        double height,
        TimeSpan? duration = null,
        IEasingFunction? easing = null,
        CancellationToken cancellationToken = default)
    {
        return Task.WhenAll(
            element.WidthAsync(
                width, duration, easing, cancellationToken),

            element.HeightAsync(
                height, duration, easing, cancellationToken));
    }

    /// <summary>
    /// Collapses an element horizontally.
    /// </summary>
    public static Task CollapseWidthAsync(
        this FrameworkElement element,
        TimeSpan? duration = null,
        IEasingFunction? easing = null,
        CancellationToken cancellationToken = default)
    {
        return element.WidthAsync(
            0, duration, easing, cancellationToken);
    }

    /// <summary>
    /// Collapses an element vertically.
    /// </summary>
    public static Task CollapseHeightAsync(
        this FrameworkElement element,
        TimeSpan? duration = null,
        IEasingFunction? easing = null,
        CancellationToken cancellationToken = default)
    {
        return element.HeightAsync(
            0, duration, easing, cancellationToken);
    }

    #endregion

    #region Sliding

    /// <summary>
    /// Slides an element from the specified direction.
    /// </summary>
    public static Task SlideInAsync(
        this UIElement element,
        SlideDirection direction,
        double distance = 30,
        TimeSpan? duration = null,
        IEasingFunction? easing = null,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var transform = GetTransform<TranslateTransform>(element);
        var offset = GetOffset(direction, distance);

        var property = direction is
            SlideDirection.Left or SlideDirection.Right
                ? TranslateTransform.XProperty
                : TranslateTransform.YProperty;

        var from = direction is
            SlideDirection.Left or SlideDirection.Right
                ? offset.X
                : offset.Y;

        return transform.AnimateAsync(
            property,
            0,
            from: from,
            duration: duration,
            easing: easing,
            cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Slides an element towards the specified direction.
    /// </summary>
    public static Task SlideOutAsync(
        this UIElement element,
        SlideDirection direction,
        double distance = 30,
        TimeSpan? duration = null,
        IEasingFunction? easing = null,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var offset = GetOffset(direction, distance);

        return direction is SlideDirection.Left or SlideDirection.Right
            ? element.TranslateXAsync(
                offset.X, duration, easing, cancellationToken)
            : element.TranslateYAsync(
                offset.Y, duration, easing, cancellationToken);
    }

    #endregion

    #region Combined Animations

    /// <summary>
    /// Fades and slides an element into position.
    /// </summary>
    public static Task FadeSlideInAsync(
        this UIElement element,
        SlideDirection direction,
        double distance = 30,
        TimeSpan? duration = null,
        IEasingFunction? easing = null,
        CancellationToken cancellationToken = default)
    {
        return Task.WhenAll(
            element.AnimateAsync(
                UIElement.OpacityProperty,
                1,
                from: 0,
                duration: duration,
                easing: easing,
                cancellationToken: cancellationToken),

            element.SlideInAsync(
                direction,
                distance,
                duration,
                easing,
                cancellationToken));
    }

    /// <summary>
    /// Fades and slides an element out of position.
    /// </summary>
    public static Task FadeSlideOutAsync(
        this UIElement element,
        SlideDirection direction,
        double distance = 30,
        TimeSpan? duration = null,
        IEasingFunction? easing = null,
        CancellationToken cancellationToken = default)
    {
        return Task.WhenAll(
            element.FadeOutAsync(
                duration, easing, cancellationToken),

            element.SlideOutAsync(
                direction,
                distance,
                duration,
                easing,
                cancellationToken));
    }

    /// <summary>
    /// Fades and scales an element into view.
    /// </summary>
    public static Task ZoomInAsync(
        this UIElement element,
        double initialScale = 0.85,
        TimeSpan? duration = null,
        IEasingFunction? easing = null,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var transform = GetTransform<ScaleTransform>(element);

        return Task.WhenAll(
            element.AnimateAsync(
                UIElement.OpacityProperty,
                1,
                from: 0,
                duration: duration,
                easing: easing,
                cancellationToken: cancellationToken),

            transform.AnimateAsync(
                ScaleTransform.ScaleXProperty,
                1,
                from: initialScale,
                duration: duration,
                easing: easing,
                cancellationToken: cancellationToken),

            transform.AnimateAsync(
                ScaleTransform.ScaleYProperty,
                1,
                from: initialScale,
                duration: duration,
                easing: easing,
                cancellationToken: cancellationToken));
    }

    /// <summary>
    /// Fades and scales an element out of view.
    /// </summary>
    public static Task ZoomOutAsync(
        this UIElement element,
        double finalScale = 0.85,
        TimeSpan? duration = null,
        IEasingFunction? easing = null,
        CancellationToken cancellationToken = default)
    {
        return Task.WhenAll(
            element.FadeOutAsync(
                duration, easing, cancellationToken),

            element.ScaleAsync(
                finalScale, duration, easing, cancellationToken));
    }

    #endregion

    #region Attention Animations

    /// <summary>
    /// Temporarily increases an element's scale before restoring it.
    /// </summary>
    public static async Task PulseAsync(
        this UIElement element,
        double scale = 1.1,
        TimeSpan? duration = null,
        IEasingFunction? easing = null,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (!AnimationSettings.CanAnimate)
            return;

        var transform = GetTransform<ScaleTransform>(element);

        var originalX = transform.ScaleX;
        var originalY = transform.ScaleY;

        var halfDuration =
            (duration ?? AnimationSettings.DefaultDuration) / 2;

        await element.ScaleAsync(
            originalX * scale,
            originalY * scale,
            halfDuration,
            easing,
            cancellationToken);

        await element.ScaleAsync(
            originalX,
            originalY,
            halfDuration,
            easing,
            cancellationToken);
    }

    /// <summary>
    /// Shakes an element horizontally.
    /// </summary>
    public static async Task ShakeAsync(
        this UIElement element,
        double distance = 8,
        int repetitions = 3,
        TimeSpan? duration = null,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (repetitions < 1)
            throw new ArgumentOutOfRangeException(nameof(repetitions));

        if (!AnimationSettings.CanAnimate)
            return;

        var transform = GetTransform<TranslateTransform>(element);
        var originalX = transform.X;

        var stepDuration =
            (duration ?? TimeSpan.FromMilliseconds(400))
            / (2.0 * repetitions + 1);

        for (var i = 0; i < repetitions; i++)
        {
            await element.TranslateXAsync(
                originalX - distance,
                stepDuration,
                cancellationToken: cancellationToken);

            await element.TranslateXAsync(
                originalX + distance,
                stepDuration,
                cancellationToken: cancellationToken);
        }

        await element.TranslateXAsync(
            originalX,
            stepDuration,
            cancellationToken: cancellationToken);
    }

    #endregion

    #region Transform Management

    /// <summary>
    /// Retrieves an existing mutable transform or adds one
    /// without discarding the element's existing render transforms.
    /// </summary>
    private static T GetTransform<T>(UIElement element)
        where T : Transform, new()
    {
        ArgumentNullException.ThrowIfNull(element);

        element.VerifyAccess();

        var current = element.RenderTransform;

        if (current is T existing && !existing.IsFrozen)
            return existing;

        TransformGroup group;

        if (current is TransformGroup existingGroup)
        {
            if (existingGroup.IsFrozen)
            {
                group = existingGroup.CloneCurrentValue();

                element.SetCurrentValue(
                    UIElement.RenderTransformProperty,
                    group);
            }
            else
            {
                group = existingGroup;
            }
        }
        else
        {
            group = new TransformGroup();

            if (current is not null &&
                !ReferenceEquals(current, Transform.Identity))
            {
                group.Children.Add(
                    current.IsFrozen
                        ? current.CloneCurrentValue()
                        : current);
            }

            element.SetCurrentValue(
                UIElement.RenderTransformProperty,
                group);
        }

        for (var i = 0; i < group.Children.Count; i++)
        {
            if (group.Children[i] is not T match)
                continue;

            if (!match.IsFrozen)
                return match;

            var clone = (T)match.CloneCurrentValue();

            group.Children[i] = clone;

            return clone;
        }

        var transform = new T();

        group.Children.Add(transform);

        return transform;
    }

    /// <summary>
    /// Calculates the translation offset for a direction.
    /// </summary>
    private static Vector GetOffset(
        SlideDirection direction,
        double distance)
    {
        return direction switch
        {
            SlideDirection.Left => new Vector(-distance, 0),
            SlideDirection.Right => new Vector(distance, 0),
            SlideDirection.Up => new Vector(0, -distance),
            SlideDirection.Down => new Vector(0, distance),

            _ => throw new ArgumentOutOfRangeException(
                nameof(direction))
        };
    }

    #endregion
}
