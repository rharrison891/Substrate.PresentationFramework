using Substrate.Core.Overlays;
using Substrate.PresentationFramework.Properties;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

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

public enum OverlayDock
{
    None,
    Left,
    Right,
    Top,
    Bottom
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
[TemplatePart(Name = PartMaximize, Type = typeof(ButtonBase))]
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
    private const string PartMaximize = "PART_Maximize";

    #endregion

    #region Fields

    private readonly Dictionary<Thumb, DragDeltaEventHandler>
        _dragHandlers = [];

    private ButtonBase? _closeButton;
    private ButtonBase? _maximizeButton;
    private Thumb? _moveThumb;
    private bool _hasMoved;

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

    public static readonly DependencyProperty CanMaximizeProperty =
        Property.Register<bool, SubstrateDockableControl>(
            defaultValue: true);

    public static readonly DependencyProperty IsMaximizedProperty =
        Property.Register<bool, SubstrateDockableControl>(
            defaultValue: false);

    public static readonly DependencyProperty DockPositionProperty =
        Property.Register<OverlayDock, SubstrateDockableControl>(
            defaultValue: OverlayDock.None);

    public static readonly DependencyProperty CanDockProperty =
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


    public bool CanMaximize
    {
        get => Get<bool>();
        set => Set(value);
    }

    public bool IsMaximized
    {
        get => Get<bool>();
        set => Set(value);
    }


    public OverlayDock DockPosition
    {
        get => Get<OverlayDock>();
        set => Set(value);
    }

    public bool CanDock
    {
        get => Get<bool>();
        set => Set(value);
    }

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

        _maximizeButton = GetTemplateChild(PartMaximize) as ButtonBase;

        _moveThumb = GetTemplateChild(PartMove) as Thumb;

        if (_closeButton is not null)
            _closeButton.Click += OnClose;

        if (_maximizeButton is not null)
            _maximizeButton.Click += OnMaximize;

        if (_moveThumb is not null)
        {
            _moveThumb.PreviewMouseLeftButtonDown += OnTitleBarMouseDown;
            _moveThumb.DragCompleted += OnMoveCompleted;
        }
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

        if (_maximizeButton is not null)
        {
            _maximizeButton.Click -= OnMaximize;
            _maximizeButton = null;
        }

        if (_moveThumb is not null)
        {
            _moveThumb.PreviewMouseLeftButtonDown -= OnTitleBarMouseDown;
            _moveThumb.DragCompleted -= OnMoveCompleted;
            _moveThumb = null;
        }

        _hasMoved = false;
    }

    #endregion

    #region Movement

    private void OnMove(object sender, DragDeltaEventArgs e)
    {
        if (!CanMove)
            return;

        if (e.HorizontalChange == 0 && e.VerticalChange == 0)
            return;

        _hasMoved = true;

        if (Parent is SubstrateOverlayPresenter host)
            UpdateDockPreview(host);

        if ((IsMaximized || DockPosition != OverlayDock.None) &&
            Parent is SubstrateOverlayPresenter presenter)
        {
            var pointer = Mouse.GetPosition(presenter);
            var relative = Mouse.GetPosition(this);

            var ratio = ActualWidth > 0
                ? Math.Clamp(relative.X / ActualWidth, 0, 1)
                : 0.5;

            var bounds = Bounds;

            bounds.X = pointer.X - (bounds.Width * ratio);
            bounds.Y = pointer.Y - relative.Y;

            SetCurrentValue(IsMaximizedProperty, false);
            SetCurrentValue(DockPositionProperty, OverlayDock.None);

            ApplyBounds(bounds);

            e.Handled = true;
            return;
        }

        Move(e.HorizontalChange, e.VerticalChange);

        e.Handled = true;
    }

    public void Move(double horizontal, double vertical)
    {
        if (!CanMove || IsMaximized || DockPosition!=OverlayDock.None)
            return;

        var bounds = Bounds;

        bounds.Offset(horizontal, vertical);

        ApplyBounds(bounds);
    }

    private void OnMoveCompleted(
        object sender, DragCompletedEventArgs e)
    {
        var hasMoved = _hasMoved;
        _hasMoved = false;

        if (Parent is not SubstrateOverlayPresenter presenter)
            return;

        presenter.ClearDockPreview();

        if (!hasMoved || e.Canceled || !CanDock || !CanMove)
            return;

        var pointer = Mouse.GetPosition(presenter);

        SetCurrentValue(
            DockPositionProperty,
            GetDockTarget(presenter, pointer));

        if (DockPosition == OverlayDock.None)
        {
            var bounds = Bounds;

            bounds.Y = Math.Clamp(
                bounds.Y,
                0,
                Math.Max(0, presenter.ActualHeight - 36));

            ApplyBounds(bounds);
        }
    }

    #endregion

    #region Docking
    private static OverlayDock GetDockTarget(
    SubstrateOverlayPresenter presenter, Point pointer)
    {
        const double threshold = 24;

        var width = presenter.ActualWidth;
        var height = presenter.ActualHeight;

        if (!new Rect(0, 0, width, height).Contains(pointer))
            return OverlayDock.None;

        if (pointer.X <= threshold)
            return OverlayDock.Left;

        if (pointer.X >= width - threshold)
            return OverlayDock.Right;

        if (pointer.Y <= threshold)
            return OverlayDock.Top;

        if (pointer.Y >= height - threshold)
            return OverlayDock.Bottom;

        return OverlayDock.None;
    }

    private void UpdateDockPreview(
        SubstrateOverlayPresenter presenter)
    {
        var pointer = Mouse.GetPosition(presenter);

        var target = CanDock
            ? GetDockTarget(presenter, pointer)
            : OverlayDock.None;

        var w = presenter.ActualWidth;
        var h = presenter.ActualHeight;

        var dockWidth = Math.Min(Bounds.Width, w);
        var dockHeight = Math.Min(Bounds.Height, h);

        var preview = target switch
        {
            OverlayDock.Left =>
                new Rect(0, 0, dockWidth, h),

            OverlayDock.Right =>
                new Rect(w - dockWidth, 0, dockWidth, h),

            OverlayDock.Top =>
                new Rect(0, 0, w, dockHeight),

            OverlayDock.Bottom =>
                new Rect(0, h - dockHeight, w, dockHeight),

            _ => Rect.Empty
        };

        presenter.ShowDockPreview(preview);
    }

    #endregion

    #region Resizing

    public void Resize(
        ResizeDirection direction,
        double horizontal,
        double vertical)
    {
        if (!CanResize || IsMaximized)
            return;

        if (DockPosition != OverlayDock.None)
        {
            ResizeDocked(direction, horizontal, vertical);
            return;
        }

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

    public void ToggleMaximize()
    {
        if (!CanMaximize)
            return;

        if (!IsMaximized)
            SetCurrentValue(DockPositionProperty, OverlayDock.None);

        SetCurrentValue(IsMaximizedProperty, !IsMaximized);
    }

    private void OnMaximize(object sender, RoutedEventArgs e)
    {
        ToggleMaximize();
    }

    private void OnTitleBarMouseDown(
        object sender,
        MouseButtonEventArgs e)
    {
        if (!CanMaximize || e.ClickCount != 2)
            return;

        ToggleMaximize();

        e.Handled = true;
    }

    private void ResizeDocked(ResizeDirection direction, double horizontal, double vertical)
    {
        var bounds = Bounds;
        switch (DockPosition, direction)
        {
            case (OverlayDock.Left, ResizeDirection.Right):
                bounds.Width = Math.Clamp(bounds.Width + horizontal, MinWidth, MaxWidth);
                break;
            case (OverlayDock.Right, ResizeDirection.Left):
                bounds.Width = Math.Clamp(bounds.Width - horizontal, MinWidth, MaxWidth);
                break;
            case (OverlayDock.Top, ResizeDirection.Bottom):
                bounds.Height = Math.Clamp(bounds.Height + vertical, MinHeight, MaxHeight);
                break;
            case (OverlayDock.Bottom, ResizeDirection.Top):
                bounds.Height = Math.Clamp(bounds.Height - vertical, MinHeight, MaxHeight);
                break;

            default:
                return;
        }

        ApplyBounds(bounds);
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