using Substrate.Core.Overlays;
using Substrate.PresentationFramework.Overlays;
using Substrate.PresentationFramework.Properties;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Windows;
using System.Windows.Input;


namespace Substrate.PresentationFramework.Controls;


/// <summary>
/// Partial class for handling the Overlay
/// </summary>

[TemplatePart(Name = "PART_OverlayPresenter", Type = typeof(SubstrateOverlayPresenter))]
public partial class SubstrateWindow
{
	#region Overlay Infrastructure

	private const string PartOverlayPresenter = "PART_OverlayPresenter";

	private SubstrateOverlayPresenter? _overlayPresenter;
    private WeakReference<UIElement>? _beforeConsole;

    public ObservableCollection<SubstrateDockableControl> OverlayItems { get; } = [];

    public IOverlayService OverlayService { get; private set; }
		= new OverlayService();

	public static readonly DependencyProperty CanShowDevConsoleProperty =
		Property.Register<bool, SubstrateWindow>(
			defaultValue: false);

	public bool CanShowDevConsole
	{
		get => Get<bool>();
		set => Set(value);
	}

	private void InitializeOverlays()
	{
		OverlayItems.CollectionChanged += OnOverlayItemsCollectionChanged;
		Closed += OnOverlayWindowClosed;

#if DEBUG
        SetCurrentValue(CanShowDevConsoleProperty, true);
#endif
	}

	private void ApplyOverlayTemplate()
	{

		_overlayPresenter =
			GetTemplateChild(PartOverlayPresenter)
			as SubstrateOverlayPresenter;

		if (_overlayPresenter is null)
			return;

		_overlayPresenter.OverlayService = OverlayService;

		SynchronizeOverlayItems();
	}

	private void OnOverlayItemsCollectionChanged(
		object? sender,
		NotifyCollectionChangedEventArgs e)
	{
		SynchronizeOverlayItems();
	}

	private void OnOverlayWindowClosed(object? sender, EventArgs e)
	{
		OverlayItems.CollectionChanged -= OnOverlayItemsCollectionChanged;
		DetachOverlayPresenter();
	}

	private void SynchronizeOverlayItems()
	{
		if (_overlayPresenter is null)
			return;

		// Remove overlays no longer in the collection.
		foreach (var overlay in _overlayPresenter.Children
			.OfType<SubstrateDockableControl>()
			.ToArray())
		{
			if (!OverlayItems.Contains(overlay))
				_overlayPresenter.RemoveOverlay(overlay);
		}

		// Attach newly added overlays.
		foreach (var overlay in OverlayItems)
		{
			if (!_overlayPresenter.Children.Contains(overlay))
				_overlayPresenter.AddOverlay(overlay);
		}
	}

	public void ShowOverlay<T>()
		where T : class, IOverlayable
	{
		if (OverlayService.Get<T>() is not { } overlay)
			return;

		overlay.Show();

		if (overlay is UIElement element)
			_overlayPresenter?.BringToFront(element);
	}

	public void HideOverlay<T>()
		where T : class, IOverlayable
	{
		OverlayService.Hide<T>();
	}

	public void ToggleOverlay<T>()
		where T : class, IOverlayable
	{
		if (OverlayService.Get<T>() is not { } overlay)
			return;

		if (overlay.IsVisible)
			overlay.Hide();
		else
			ShowOverlay<T>();
	}

    #endregion

    #region Dependency Injection

    /// <summary>
    /// Configures the overlay infrastructure using externally
    /// supplied services and overlay instances.
    /// </summary>
    protected void ConfigureOverlays(
        IOverlayService service,
        IEnumerable<IOverlayable> overlays,
        IDeveloperConsole? developerConsole = null)
    {
        ArgumentNullException.ThrowIfNull(service);
        ArgumentNullException.ThrowIfNull(overlays);

        OverlayService = service;

        AttachToastService();

        if (_overlayPresenter is not null)
            _overlayPresenter.OverlayService = service;

        foreach (var overlay in overlays)
            RegisterOverlay(overlay);

        if (developerConsole is not null)
            RegisterOverlay(developerConsole);
    }

    /// <summary>
    /// Attaches an overlay to the window.
    /// </summary>
    public void RegisterOverlay(IOverlayable overlay)
    {
        ArgumentNullException.ThrowIfNull(overlay);

        if (overlay is not SubstrateDockableControl control)
        {
            throw new ArgumentException(
                "The overlay must derive from SubstrateDockableControl.",
                nameof(overlay));
        }

        if (!OverlayItems.Contains(control))
            OverlayItems.Add(control);
    }

    /// <summary>
    /// Removes an overlay from the window.
    /// </summary>
    public void UnregisterOverlay(IOverlayable overlay)
    {
        if (overlay is SubstrateDockableControl control)
            OverlayItems.Remove(control);
    }

    #endregion

    #region Toast Notifications

    private void AttachToastService()
    {
        DetachToastService();

        if (GetTemplateChild("PART_ToastHost")
            is not SubstrateToastHost)
            return;

        _toastSubscription = OverlayService;
        _toastSubscription.ToastRequested += OnToastRequested;
    }

    private void DetachToastService()
    {
        if (_toastSubscription is not null)
            _toastSubscription.ToastRequested -= OnToastRequested;

        _toastSubscription = null;
    }

    private void OnToastRequested(object? sender, ToastRequest e)
    {
        if (!Dispatcher.CheckAccess())
        {
            Dispatcher.InvokeAsync(() =>
                OnToastRequested(sender, e));

            return;
        }

        if (!ReferenceEquals(sender, _toastSubscription))
            return;

        ShowToast(e.Message, e.Severity, e.Title, e.Duration);
    }

    #endregion

    private IOverlayService? _toastSubscription;

    partial void BeforeApplyTemplate() => DetachOverlayPresenter();

	private void DetachOverlayPresenter()
	{
        DetachToastService();
        if (OverlayService.Get<IDeveloperConsole>() is { } console)
            console.VisibilityChanged -= RestoreConsoleFocus;
        _beforeConsole = null;
		var presenter = _overlayPresenter;
		_overlayPresenter = null;
		presenter?.Children.Clear();
	}

    partial void AfterApplyTemplate()
    {
        ApplyOverlayTemplate();
        AttachToastService();
    }

    partial void AfterPreviewKeyDown(KeyEventArgs e)
	{
		if (e.Handled || e.IsRepeat)
			return;

		if (e.Key == Key.F12 && CanShowDevConsole)
		{
			if (OverlayService.Get<IDeveloperConsole>() is not { } console)
				return;

            if (!console.IsVisible && console is SubstrateDockableControl panel)
            {
                if (Keyboard.FocusedElement is UIElement previous && GetWindow(previous) == this)
                    _beforeConsole = new(previous);
                console.VisibilityChanged -= RestoreConsoleFocus;
                console.VisibilityChanged += RestoreConsoleFocus;
                // Wait for the formerly collapsed content to receive its template.
                Dispatcher.InvokeAsync(() =>
                {
                    if (IsActive && panel.IsVisible && GetWindow(panel) == this && !panel.IsKeyboardFocusWithin)
                        panel.MoveFocus(new TraversalRequest(FocusNavigationDirection.First));
                }, System.Windows.Threading.DispatcherPriority.Input);
            }
			ToggleOverlay<IDeveloperConsole>();

			e.Handled = true;
		}
	}

    private void RestoreConsoleFocus(object? sender, EventArgs args)
    {
        if (sender is not IDeveloperConsole console || console is UIElement { IsVisible: true })
            return;
        console.VisibilityChanged -= RestoreConsoleFocus;
        var before = _beforeConsole;
        _beforeConsole = null;
        if (before is null) return;
        Dispatcher.InvokeAsync(() =>
        {
            if (IsActive && before.TryGetTarget(out var previous) && previous.IsVisible &&
                previous.IsEnabled && GetWindow(previous) == this && !console.IsVisible &&
                (Keyboard.FocusedElement is null || Keyboard.FocusedElement == this ||
                 console is UIElement { IsKeyboardFocusWithin: true }))
                previous.Focus();
        }, System.Windows.Threading.DispatcherPriority.Input);
    }
}
