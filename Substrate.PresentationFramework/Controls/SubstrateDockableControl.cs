using Substrate.Core.Overlays;
using Substrate.PresentationFramework.Properties;
using System.Windows;
using System.Windows.Controls.Primitives;

namespace Substrate.PresentationFramework.Controls;

[Flags]
public enum ResizeDirection
{
    None = 0,

    Left = 1,
    Top = 2,
    Right = 4,
    Bottom = 8,

    TopLeft = Top | Left,
    TopRight = Top | Right,

    BottomLeft = Bottom | Left,
    BottomRight = Bottom | Right
}

[TemplatePart(Name = PartMove, Type = typeof(Thumb))]
[TemplatePart(Name = PartResizeLeft, Type = typeof(Thumb))]
[TemplatePart(Name = PartResizeRight, Type = typeof(Thumb))]
[TemplatePart(Name = PartResizeTop, Type = typeof(Thumb))]
[TemplatePart(Name = PartResizeBottom, Type = typeof(Thumb))]
[TemplatePart(Name = PartResizeTopLeft, Type = typeof(Thumb))]
[TemplatePart(Name = PartResizeTopRight, Type = typeof(Thumb))]
[TemplatePart(Name = PartResizeBottomLeft, Type = typeof(Thumb))]
[TemplatePart(Name = PartResizeBottomRight, Type = typeof(Thumb))]
[TemplatePart(Name = PartClose, Type = typeof(ButtonBase))]
public class SubstrateDockableControl : SubstrateContentControl, IOverlayable
{
    #region Constants

    private const string PartMove = "PART_Move";

    private const string PartResizeLeft = "PART_ResizeLeft";
    private const string PartResizeRight = "PART_ResizeRight";
    private const string PartResizeTop = "PART_ResizeTop";
    private const string PartResizeBottom = "PART_ResizeBottom";

    private const string PartResizeTopLeft = "PART_ResizeTopLeft";
    private const string PartResizeTopRight = "PART_ResizeTopRight";
    private const string PartResizeBottomLeft = "PART_ResizeBottomLeft";
    private const string PartResizeBottomRight = "PART_ResizeBottomRight";

    private const string PartClose = "PART_Close";

    #endregion

    #region Fields

    private readonly Dictionary<Thumb, DragDeltaEventHandler>
        _dragHandlers = [];

    private ButtonBase? _closeButton;

    #endregion

    #region Constructors

    static SubstrateDockableControl()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(SubstrateDockableControl),
            new FrameworkPropertyMetadata(
                typeof(SubstrateDockableControl)));
    }

    public SubstrateDockableControl()
    {
        IsVisibleChanged += OnControlVisibilityChanged;
    }

    #endregion

    #region Dependency Properties

    public static readonly DependencyProperty TitleProperty =
        Property.Register<string, SubstrateDockableControl>(
            defaultValue: string.Empty);

    public static readonly DependencyProperty BoundsProperty =
        Property.Register<Rect, SubstrateDockableControl>(
            defaultValue: new Rect(40, 40, 800, 500));

    public static readonly DependencyProperty CanMoveProperty =
        Property.Register<bool, SubstrateDockableControl>(
            defaultValue: true);

    public static readonly DependencyProperty CanResizeProperty =
        Property.Register<bool, SubstrateDockableControl>(
            defaultValue: true);

    public static readonly DependencyProperty CanCloseProperty =
        Property.Register<bool, SubstrateDockableControl>(
            defaultValue: true);

    #endregion

    #region Properties

    public string Title
    {
        get => Get<string>();
        set => Set(value);
    }

    public Rect Bounds
    {
        get => Get<Rect>();
        set => Set(value);
    }

    public bool CanMove
    {
        get => Get<bool>();
        set => Set(value);
    }

    public bool CanResize
    {
        get => Get<bool>();
        set => Set(value);
    }

    public bool CanClose
    {
        get => Get<bool>();
        set => Set(value);
    }

    bool IOverlayable.IsVisible =>
        Visibility == Visibility.Visible;

    #endregion

    #region Events

    public event EventHandler? VisibilityChanged;

    #endregion

    #region Template

    public override void OnApplyTemplate()
    {
        DetachTemplateParts();

        base.OnApplyTemplate();

        AttachThumb(PartMove, OnMove);

        AttachResize(PartResizeLeft, ResizeDirection.Left);
        AttachResize(PartResizeRight, ResizeDirection.Right);
        AttachResize(PartResizeTop, ResizeDirection.Top);
        AttachResize(PartResizeBottom, ResizeDirection.Bottom);

        AttachResize(
            PartResizeTopLeft,
            ResizeDirection.Top | ResizeDirection.Left);

        AttachResize(
            PartResizeTopRight,
            ResizeDirection.Top | ResizeDirection.Right);

        AttachResize(
            PartResizeBottomLeft,
            ResizeDirection.Bottom | ResizeDirection.Left);

        AttachResize(
            PartResizeBottomRight,
            ResizeDirection.Bottom | ResizeDirection.Right);

        _closeButton = GetTemplateChild(PartClose) as ButtonBase;

        if (_closeButton is not null)
            _closeButton.Click += OnClose;
    }

    private void AttachThumb(
        string name,
        DragDeltaEventHandler handler)
    {
        if (GetTemplateChild(name) is not Thumb thumb)
            return;

        thumb.DragDelta += handler;

        _dragHandlers.Add(thumb, handler);
    }

    private void AttachResize(
        string name,
        ResizeDirection direction)
    {
        AttachThumb(name, (_, e) =>
        {
            if (!CanResize)
                return;

            Resize(
                direction,
                e.HorizontalChange,
                e.VerticalChange);

            e.Handled = true;
        });
    }

    private void DetachTemplateParts()
    {
        foreach (var entry in _dragHandlers)
            entry.Key.DragDelta -= entry.Value;

        _dragHandlers.Clear();

        if (_closeButton is not null)
        {
            _closeButton.Click -= OnClose;
            _closeButton = null;
        }
    }

    #endregion

    #region Movement

    private void OnMove(
        object sender,
        DragDeltaEventArgs e)
    {
        if (!CanMove)
            return;

        Move(e.HorizontalChange, e.VerticalChange);

        e.Handled = true;
    }

    public void Move(double horizontal, double vertical)
    {
        if (!CanMove)
            return;

        var bounds = Bounds;

        bounds.Offset(horizontal, vertical);

        ApplyBounds(bounds);
    }

    #endregion

    #region Resizing

    public void Resize(
        ResizeDirection direction,
        double horizontal,
        double vertical)
    {
        if (!CanResize)
            return;

        var bounds = Bounds;

        var left = bounds.Left;
        var top = bounds.Top;
        var right = bounds.Right;
        var bottom = bounds.Bottom;

        if (direction.HasFlag(ResizeDirection.Left))
        {
            left = Math.Clamp(
                left + horizontal,
                right - MaxWidth,
                right - MinWidth);
        }

        if (direction.HasFlag(ResizeDirection.Right))
        {
            right = Math.Clamp(
                right + horizontal,
                left + MinWidth,
                left + MaxWidth);
        }

        if (direction.HasFlag(ResizeDirection.Top))
        {
            top = Math.Clamp(
                top + vertical,
                bottom - MaxHeight,
                bottom - MinHeight);
        }

        if (direction.HasFlag(ResizeDirection.Bottom))
        {
            bottom = Math.Clamp(
                bottom + vertical,
                top + MinHeight,
                top + MaxHeight);
        }

        ApplyBounds(new Rect(
            left,
            top,
            right - left,
            bottom - top));
    }

    #endregion

    #region Bounds

    protected virtual void ApplyBounds(Rect bounds)
    {
        SetCurrentValue(BoundsProperty, bounds);
    }

    #endregion

    #region Visibility

    public virtual void Show()
    {
        SetCurrentValue(
            VisibilityProperty,
            Visibility.Visible);
    }

    public virtual void Hide()
    {
        SetCurrentValue(
            VisibilityProperty,
            Visibility.Collapsed);
    }

    private void OnClose(
        object sender,
        RoutedEventArgs e)
    {
        if (CanClose)
            Hide();
    }

    private void OnControlVisibilityChanged(
        object sender,
        DependencyPropertyChangedEventArgs e)
    {
        VisibilityChanged?.Invoke(this, EventArgs.Empty);
    }

    #endregion
}