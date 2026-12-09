using Substrate.Core.Overlays;
using Substrate.PresentationFramework.Overlays;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Substrate.PresentationFramework.Controls;

public class SubstrateOverlayPresenter : Canvas
{
    #region Fields

    private IOverlayService _overlayService = new OverlayService();

    #endregion

    #region Constructors

    public SubstrateOverlayPresenter()
    {
        ClipToBounds = true;

        AddHandler(
            PreviewMouseDownEvent,
            new MouseButtonEventHandler(OnOverlayMouseDown),
            true);
    }

    #endregion

    #region Properties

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

    public void AddOverlay(UIElement element)
    {
        ArgumentNullException.ThrowIfNull(element);

        if (Children.Contains(element))
            return;

        Children.Add(element);
    }

    public void RemoveOverlay(UIElement element)
    {
        ArgumentNullException.ThrowIfNull(element);

        Children.Remove(element);
    }

    #endregion

    #region Activation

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
        object sender,
        MouseButtonEventArgs e)
    {
        if (e.OriginalSource is not DependencyObject source)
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
}