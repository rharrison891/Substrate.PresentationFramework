using Substrate.Core.Overlays;
using Substrate.PresentationFramework.Properties;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace Substrate.PresentationFramework.Controls;

/// <summary>Specifies which edges move during a resize operation.</summary>
[Flags]
public enum ResizeDirection
{
    /// <summary>Leaves all edges fixed.</summary>
    None = 0,

    /// <summary>Moves the left edge.</summary>
    Left = 1,

    /// <summary>Moves the top edge.</summary>
    Top = 2,

    /// <summary>Moves the right edge.</summary>
    Right = 4,

    /// <summary>Moves the bottom edge.</summary>
    Bottom = 8,

    /// <summary>Moves the top left corner.</summary>
    TopLeft = Top | Left,

    /// <summary>Moves the top right corner.</summary>
    TopRight = Top | Right,

    /// <summary>Moves the bottom left corner.</summary>
    BottomLeft = Bottom | Left,

    /// <summary>Moves the bottom right corner.</summary>
    BottomRight = Bottom | Right
}

/// <summary>Specifies the edge of the presenter occupied by a docked overlay.</summary>
public enum OverlayDock
{
    /// <summary>Floats within the presenter.</summary>
    None,

    /// <summary>Docks to the left edge.</summary>
    Left,

    /// <summary>Docks to the right edge.</summary>
    Right,

    /// <summary>Docks to the top edge.</summary>
    Top,

    /// <summary>Docks to the bottom edge.</summary>
    Bottom
}

/// <summary>Hosts movable content that can dock within an overlay presenter.</summary>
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

    private readonly Dictionary<Thumb, DragDeltaEventHandler>
        _dragHandlers = [];

    private ButtonBase? _closeButton;
    private ButtonBase? _maximizeButton;
    private Thumb? _moveThumb;
    private bool _hasMoved;

    #region Constructors

    static SubstrateDockableControl()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(SubstrateDockableControl),
            new FrameworkPropertyMetadata(
                typeof(SubstrateDockableControl)));
    }

    /// <summary>Initializes the overlay and its visibility tracking.</summary>
    public SubstrateDockableControl()
    {
        IsVisibleChanged += OnControlVisibilityChanged;
    }

    #endregion

    #region Dependency Properties

    /// <summary>Identifies the <see cref="Title"/> dependency property.</summary>
    public static readonly DependencyProperty TitleProperty =
        Property.Register<string, SubstrateDockableControl>(
            defaultValue: string.Empty);

    /// <summary>Identifies the <see cref="Bounds"/> dependency property.</summary>
    public static readonly DependencyProperty BoundsProperty =
        Property.Register<Rect, SubstrateDockableControl>(
            defaultValue: new Rect(40, 40, 800, 500));

    /// <summary>Identifies the <see cref="CanMove"/> dependency property.</summary>
    public static readonly DependencyProperty CanMoveProperty =
        Property.Register<bool, SubstrateDockableControl>(
            defaultValue: true);

    /// <summary>Identifies the <see cref="CanResize"/> dependency property.</summary>
    public static readonly DependencyProperty CanResizeProperty =
        Property.Register<bool, SubstrateDockableControl>(
            defaultValue: true);

    /// <summary>Identifies the <see cref="CanClose"/> dependency property.</summary>
    public static readonly DependencyProperty CanCloseProperty =
        Property.Register<bool, SubstrateDockableControl>(
            defaultValue: true);

    /// <summary>Identifies the <see cref="CanMaximize"/> dependency property.</summary>
    public static readonly DependencyProperty CanMaximizeProperty =
        Property.Register<bool, SubstrateDockableControl>(
            defaultValue: true);

    /// <summary>Identifies the <see cref="IsMaximized"/> dependency property.</summary>
    public static readonly DependencyProperty IsMaximizedProperty =
        Property.Register<bool, SubstrateDockableControl>(
            defaultValue: false);

    /// <summary>Identifies the <see cref="DockPosition"/> dependency property.</summary>
    public static readonly DependencyProperty DockPositionProperty =
        Property.Register<OverlayDock, SubstrateDockableControl>(
            defaultValue: OverlayDock.None);

    /// <summary>Identifies the <see cref="CanDock"/> dependency property.</summary>
    public static readonly DependencyProperty CanDockProperty =
        Property.Register<bool, SubstrateDockableControl>(
            defaultValue: true);

    #endregion

    #region Properties

    /// <summary>Gets or sets the caption shown in the overlay header.</summary>
    public string Title
    {
        get => Get<string>();
        set => Set(value);
    }

    /// <summary>Gets or sets the rectangle occupied within the presenter.</summary>
    public Rect Bounds
    {
        get => Get<Rect>();
        set => Set(value);
    }

    /// <summary>Allows the user to drag the overlay.</summary>
    public bool CanMove
    {
        get => Get<bool>();
        set => Set(value);
    }

    /// <summary>Allows resizing with the template handles.</summary>
    public bool CanResize
    {
        get => Get<bool>();
        set => Set(value);
    }

    /// <summary>Allows the close button to dismiss the overlay.</summary>
    public bool CanClose
    {
        get => Get<bool>();
        set => Set(value);
    }

    /// <summary>Allows the user to maximize and restore the overlay.</summary>
    public bool CanMaximize
    {
        get => Get<bool>();
        set => Set(value);
    }

    /// <summary>Indicates whether the overlay fills its presenter.</summary>
    public bool IsMaximized
    {
        get => Get<bool>();
        set => Set(value);
    }

    /// <summary>Gets or sets the edge occupied by the overlay.</summary>
    public OverlayDock DockPosition
    {
        get => Get<OverlayDock>();
        set => Set(value);
    }

    /// <summary>Allows the overlay to dock when dragged.</summary>
    public bool CanDock
    {
        get => Get<bool>();
        set => Set(value);
    }

    #endregion

    bool IOverlayable.IsVisible =>
        Visibility == Visibility.Visible;

    /// <inheritdoc/>
    public event EventHandler? VisibilityChanged;

    #region Template

    /// <inheritdoc/>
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

    /// <summary>Offsets the overlay by the supplied horizontal and vertical distances.</summary>
    public void Move(double horizontal, double vertical)
    {
        if (!CanMove || IsMaximized || DockPosition != OverlayDock.None)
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

    /// <summary>Adjusts the selected edges by the supplied drag distances.</summary>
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

    /// <summary>Switches between maximized and restored bounds.</summary>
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

    /// <summary>Applies the rectangle to the position and size of the overlay.</summary>
    protected virtual void ApplyBounds(Rect bounds)
    {
        SetCurrentValue(BoundsProperty, bounds);
    }

    #region Visibility

    /// <inheritdoc/>
    public virtual void Show()
    {
        SetCurrentValue(
            VisibilityProperty,
            Visibility.Visible);
    }

    /// <inheritdoc/>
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
