using Substrate.Core.Overlays;
using Substrate.PresentationFramework.Overlays;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Media3D;

namespace Substrate.PresentationFramework.Controls;

/// <summary>Positions overlays on a canvas and manages their stacking order.</summary>
public class SubstrateOverlayPresenter : Canvas
{
    private IOverlayService _overlayService = new OverlayService();

    private Rect _dockPreview = Rect.Empty;

    private static readonly DependencyProperty PreviewBoundsProperty =
        DependencyProperty.Register(nameof(PreviewBounds), typeof(Rect), typeof(SubstrateOverlayPresenter),
            new FrameworkPropertyMetadata(Rect.Empty, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>Initializes clipping and pointer activation for overlays.</summary>
    public SubstrateOverlayPresenter()
    {
        ClipToBounds = true;

        AddHandler(
            PreviewMouseDownEvent,
            new MouseButtonEventHandler(OnOverlayMouseDown),
            true);
    }

    #region Properties

    /// <summary>Gets the rectangle reserved for the docking preview.</summary>
    public Rect PreviewBounds => (Rect)GetValue(PreviewBoundsProperty);

    /// <summary>Gets or sets the service that tracks overlay children.</summary>
    public IOverlayService OverlayService
    {
        get => _overlayService;
        set
        {
            ArgumentNullException.ThrowIfNull(value);

            if (ReferenceEquals(_overlayService, value))
                return;

            foreach (var overlay in Children.OfType<IOverlayable>())
                _overlayService.Unregister(overlay);

            _overlayService = value;

            foreach (var overlay in Children.OfType<IOverlayable>())
                _overlayService.Register(overlay);
        }
    }

    #endregion

    #region Child Management

    /// <inheritdoc/>
    protected override void OnVisualChildrenChanged(
        DependencyObject visualAdded,
        DependencyObject visualRemoved)
    {
        base.OnVisualChildrenChanged(
            visualAdded,
            visualRemoved);

        if (visualRemoved is IOverlayable removed)
            OverlayService.Unregister(removed);

        if (visualAdded is IOverlayable added)
            OverlayService.Register(added);

        if (visualAdded is UIElement element)
            BringToFront(element);
    }

    #endregion

    #region Overlay Management

    /// <summary>Adds an element to the presenter.</summary>
    public void AddOverlay(UIElement element)
    {
        ArgumentNullException.ThrowIfNull(element);

        if (Children.Contains(element))
            return;

        Children.Add(element);
    }

    /// <summary>Removes an element from the presenter.</summary>
    public void RemoveOverlay(UIElement element)
    {
        ArgumentNullException.ThrowIfNull(element);

        Children.Remove(element);
    }

    #endregion

    #region Activation

    /// <summary>Raises the element above the other overlays.</summary>
    public void BringToFront(UIElement element)
    {
        if (!Children.Contains(element))
            return;

        var ordered = Children
            .OfType<UIElement>()
            .Where(child => !ReferenceEquals(child, element))
            .OrderBy(child => GetZIndex(child))
            .ToArray();

        for (var index = 0; index < ordered.Length; index++)
            SetZIndex(ordered[index], index);

        SetZIndex(element, ordered.Length);
    }

    private void OnOverlayMouseDown(
        object sender, MouseButtonEventArgs e)
    {
        var source = e.OriginalSource as DependencyObject;

        // Resolve non-visual content elements to their parent.
        while (source is ContentElement content)
        {
            source = (content as FrameworkContentElement)?.Parent
                     ?? ContentOperations.GetParent(content);
        }

        if (source is not Visual && source is not Visual3D)
            return;

        foreach (UIElement child in Children)
        {
            if (ReferenceEquals(child, source) ||
                child.IsAncestorOf(source))
            {
                BringToFront(child);
                return;
            }
        }
    }

    #endregion

    #region Docking

    private void AnimatePreview(Rect from, Rect to)
    {
        SetValue(PreviewBoundsProperty, to);
        BeginAnimation(PreviewBoundsProperty, new RectAnimation(from, to, TimeSpan.FromMilliseconds(180))
        {
            EasingFunction = new CubicEase
            {
                EasingMode = EasingMode.EaseOut
            },
            FillBehavior = FillBehavior.Stop
        });
    }

    internal void ShowDockPreview(Rect bounds)
    {
        if (_dockPreview == bounds)
            return;

        _dockPreview = bounds;

        if (bounds.IsEmpty)
        {
            BeginAnimation(PreviewBoundsProperty, null);
            SetValue(PreviewBoundsProperty, Rect.Empty);
            return;
        }

        var from = PreviewBounds;

        if (from.IsEmpty)
        {
            // Begin at the centre of the docking target.
            from = new Rect(
                bounds.X + bounds.Width / 2,
                bounds.Y + bounds.Height / 2,
                0,
                0);
        }

        AnimatePreview(from, bounds);
    }

    internal void ClearDockPreview()
    {
        ShowDockPreview(Rect.Empty);
    }

    /// <inheritdoc/>
    protected override void OnRender(DrawingContext dc)
    {
        base.OnRender(dc);

        var bounds = PreviewBounds;

        if (bounds.IsEmpty)
            return;

        var brush = TryFindResource("Substrate.Brush.Accent") as Brush
                    ?? SystemColors.HighlightBrush;

        dc.PushOpacity(0.2);
        dc.DrawRectangle(brush, null, bounds);
        dc.Pop();

        dc.DrawRectangle(
            null,
            new Pen(brush, 1),
            bounds);
    }

    #endregion
}
