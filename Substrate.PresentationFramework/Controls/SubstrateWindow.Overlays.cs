using Substrate.Core.Overlays;
using Substrate.PresentationFramework.Overlays;
using Substrate.PresentationFramework.Properties;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace Substrate.PresentationFramework.Controls;

[TemplatePart(Name = "PART_OverlayPresenter", Type = typeof(SubstrateOverlayPresenter))]
[TemplatePart(Name = "PART_InfoBarHost", Type = typeof(SubstrateInfoBar))]
[TemplatePart(Name = "PART_ModalLayer", Type = typeof(Grid))]
[TemplatePart(Name = "PART_ModalPresenter", Type = typeof(SubstrateOverlayPresenter))]
public partial class SubstrateWindow
{
    #region Overlay State

    private const string PartOverlayPresenter = "PART_OverlayPresenter";
    private IOverlayService? _infoBarSubscription;
    private IOverlayService? _toastSubscription;
    private IOverlayService? _dialogSubscription;

    private SubstrateDialog? _activeDialog;
    private DialogRequest? _activeDialogRequest;

    private Grid? _modalLayer;
    private SubstrateOverlayPresenter? _modalPresenter;

    private WeakReference<UIElement>? _beforeDialog;
    private SubstrateOverlayPresenter? _overlayPresenter;
    private WeakReference<UIElement>? _beforeConsole;

    /// <summary>Gets the dockable controls hosted by this window.</summary>
    public ObservableCollection<SubstrateDockableControl> OverlayItems { get; } = [];

    /// <summary>Gets the service coordinating overlays for this window.</summary>
    public IOverlayService OverlayService { get; private set; }
        = new OverlayService();

    /// <summary>Identifies the <see cref="CanShowDevConsole"/> dependency property.</summary>
    public static readonly DependencyProperty CanShowDevConsoleProperty =
        Property.Register<bool, SubstrateWindow>(
            defaultValue: false);

    /// <summary>Controls access to the developer console.</summary>
    public bool CanShowDevConsole
    {
        get => Get<bool>();
        set => Set(value);
    }

    #endregion

    #region Overlay Lifecycle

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

    #endregion

    #region Overlay Visibility

    /// <summary>Shows the first matching overlay and brings its visual element to the front.</summary>
    public void ShowOverlay<T>()
        where T : class, IOverlayable
    {
        if (OverlayService.Get<T>() is not { } overlay)
            return;

        overlay.Show();

        if (overlay is UIElement element)
            _overlayPresenter?.BringToFront(element);
    }

    /// <summary>Hides the first registered overlay of the requested type.</summary>
    public void HideOverlay<T>()
        where T : class, IOverlayable
    {
        OverlayService.Hide<T>();
    }

    /// <summary>Toggles the first registered overlay of the requested type.</summary>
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

    #region Overlay Registration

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

        if (OverlayService.Get<IDeveloperConsole>() is { } previousConsole)
            previousConsole.VisibilityChanged -= RestoreConsoleFocus;
        _beforeConsole = null;
        OverlayService = service;

        AttachToastService();
        AttachInfoBarService();
        AttachDialogService();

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

    #region Information Bar

    private void AttachInfoBarService()
    {
        DetachInfoBarService();

        if (GetTemplateChild("PART_InfoBarHost")
            is not SubstrateInfoBar)
            return;

        _infoBarSubscription = OverlayService;

        _infoBarSubscription.InfoBarRequested += OnInfoBarRequested;
        _infoBarSubscription.InfoBarHideRequested += OnInfoBarHideRequested;
    }

    private void DetachInfoBarService()
    {
        if (_infoBarSubscription is not null)
        {
            _infoBarSubscription.InfoBarRequested -= OnInfoBarRequested;
            _infoBarSubscription.InfoBarHideRequested -= OnInfoBarHideRequested;
        }

        _infoBarSubscription = null;
    }

    private void OnInfoBarRequested(object? sender, InfoBarRequest e)
    {
        if (!Dispatcher.CheckAccess())
        {
            Dispatcher.InvokeAsync(() =>
                OnInfoBarRequested(sender, e));

            return;
        }

        if (!ReferenceEquals(sender, _infoBarSubscription))
            return;

        if (GetTemplateChild("PART_InfoBarHost")
            is not SubstrateInfoBar host)
            return;

        host.SetCurrentValue(SubstrateInfoBar.TitleProperty, e.Title);
        host.SetCurrentValue(SubstrateInfoBar.SeverityProperty, e.Severity);
        host.SetCurrentValue(SubstrateInfoBar.ContentProperty, e.Message);
        host.SetCurrentValue(SubstrateInfoBar.IsOpenProperty, true);
    }

    private void OnInfoBarHideRequested(object? sender, EventArgs e)
    {
        if (!Dispatcher.CheckAccess())
        {
            Dispatcher.InvokeAsync(() =>
                OnInfoBarHideRequested(sender, e));

            return;
        }

        if (!ReferenceEquals(sender, _infoBarSubscription))
            return;

        if (GetTemplateChild("PART_InfoBarHost")
            is SubstrateInfoBar host)
        {
            host.SetCurrentValue(SubstrateInfoBar.IsOpenProperty, false);
        }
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

    #region Dialogs

    private void AttachDialogService()
    {
        DetachDialogService();

        _modalLayer =
            GetTemplateChild("PART_ModalLayer") as Grid;

        _modalPresenter =
            GetTemplateChild("PART_ModalPresenter")
                as SubstrateOverlayPresenter;

        if (_modalLayer is null || _modalPresenter is null)
            return;

        _dialogSubscription = OverlayService;
        _dialogSubscription.DialogRequested += OnDialogRequested;
    }

    private void DetachDialogService()
    {
        if (_dialogSubscription is not null)
            _dialogSubscription.DialogRequested -= OnDialogRequested;

        _dialogSubscription = null;

        if (_activeDialog is not null)
            FinishDialog(Core.Overlays.DialogResult.Cancel);

        _modalLayer = null;
        _modalPresenter = null;
    }

    private async void OnDialogRequested(
        object? sender,
        DialogRequest request)
    {
        try
        {
            if (Dispatcher.CheckAccess())
            {
                PresentDialog(sender, request);
            }
            else
            {
                await Dispatcher.InvokeAsync(() =>
                    PresentDialog(sender, request)).Task.ConfigureAwait(false);
            }
        }
        catch (OperationCanceledException)
        {
            request.TryComplete(Core.Overlays.DialogResult.Cancel);
        }
        catch (Exception exception)
        {
            request.TryFail(exception);
        }
    }

    private void PresentDialog(
        object? sender,
        DialogRequest request)
    {
        if (Dispatcher.HasShutdownStarted ||
            request.Completion.IsCompleted ||
            !ReferenceEquals(sender, _dialogSubscription) ||
            _modalLayer is null ||
            _modalPresenter is null ||
            _activeDialog is not null)
        {
            request.TryComplete(Core.Overlays.DialogResult.None);
            return;
        }

        if (Keyboard.FocusedElement is UIElement previous)
            _beforeDialog = new(previous);

        SubstrateDialog dialog;

        if (request is PromptRequest prompt)
        {
            dialog = new SubstratePrompt
            {
                InputText = prompt.InitialValue
            };
        }
        else
        {
            dialog = new SubstrateDialog();
        }

        dialog.Title = request.Title;
        dialog.Content = request.Message;
        dialog.Buttons = request.Buttons;
        dialog.Severity = request.Severity;

        _activeDialog = dialog;
        _activeDialogRequest = request;

        Dispatcher.ShutdownStarted += OnDialogShutdown;
        _modalPresenter.SizeChanged += OnModalSizeChanged;
        dialog.Completed += OnDialogCompleted;
        _ = ObserveDialogCompletionAsync(request);

        _modalPresenter.AddOverlay(dialog);

        _modalLayer.Visibility = Visibility.Visible;

        dialog.Show();

        _modalLayer.UpdateLayout();

        var bounds = dialog.Bounds;

        bounds.X = Math.Max(0,
            (_modalPresenter.ActualWidth - bounds.Width) / 2);

        bounds.Y = Math.Max(0,
            (_modalPresenter.ActualHeight - bounds.Height) / 2);

        dialog.Bounds = bounds;

        Dispatcher.InvokeAsync(() =>
        {
            if (ReferenceEquals(_activeDialog, dialog))
            {
                dialog.MoveFocus(
                    new TraversalRequest(
                        FocusNavigationDirection.First));
            }
        }, DispatcherPriority.Input);
    }

    // Another subscriber can finish or fault a request after presentation starts.
    private async Task ObserveDialogCompletionAsync(DialogRequest request)
    {
        try
        {
            await request.Completion.ConfigureAwait(false);
        }
        catch (Exception)
        {
            // The caller receives the original failure through Completion.
        }

        if (!Dispatcher.HasShutdownStarted)
        {
            _ = Dispatcher.BeginInvoke(() =>
            {
                if (ReferenceEquals(_activeDialogRequest, request))
                    FinishDialog(Core.Overlays.DialogResult.Cancel);
            });
        }
    }

    private void OnDialogShutdown(object? sender, EventArgs e) =>
        FinishDialog(Core.Overlays.DialogResult.Cancel);

    private void OnModalSizeChanged(object sender, SizeChangedEventArgs e) =>
        _activeDialog?.Move(0, 0);

    private void OnDialogCompleted(
        object? sender,
        DialogResult result)
    {
        if (ReferenceEquals(sender, _activeDialog))
            FinishDialog(result);
    }

    private void FinishDialog(DialogResult result)
    {
        var dialog = _activeDialog;
        var request = _activeDialogRequest;
        var previous = _beforeDialog;

        if (request is PromptRequest promptRequest &&
            dialog is SubstratePrompt prompt)
        {
            promptRequest.Value = result == Core.Overlays.DialogResult.OK
                ? prompt.InputText
                : null;
        }

        Dispatcher.ShutdownStarted -= OnDialogShutdown;
        if (_modalPresenter is not null)
            _modalPresenter.SizeChanged -= OnModalSizeChanged;

        _activeDialog = null;
        _activeDialogRequest = null;
        _beforeDialog = null;

        if (dialog is not null)
        {
            dialog.Completed -= OnDialogCompleted;
            try
            {
                _modalPresenter?.RemoveOverlay(dialog);
            }
            catch (Exception exception)
            {
                request?.TryFail(exception);
            }
        }

        try
        {
            if (_modalLayer is not null)
                _modalLayer.Visibility = Visibility.Collapsed;
        }
        catch (Exception exception)
        {
            request?.TryFail(exception);
        }

        request?.TryComplete(result);

        if (Dispatcher.HasShutdownStarted || previous is null)
            return;

        Dispatcher.InvokeAsync(() =>
        {
            if (_activeDialog is null &&
                IsActive &&
                previous.TryGetTarget(out var target) &&
                target.IsVisible &&
                target.IsEnabled &&
                GetWindow(target) == this)
            {
                target.Focus();
            }
        }, DispatcherPriority.Input);
    }

    #endregion

    #region Template Lifecycle

    /// <inheritdoc/>
    protected override void OnTemplateChanged(ControlTemplate oldTemplate, ControlTemplate newTemplate)
    {
        if (oldTemplate is not null)
            DetachOverlayPresenter();

        base.OnTemplateChanged(oldTemplate, newTemplate);
    }

    partial void BeforeApplyTemplate() => DetachOverlayPresenter();

    private void DetachOverlayPresenter()
    {
        DetachToastService();
        DetachInfoBarService();
        DetachDialogService();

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
        AttachInfoBarService();
        AttachDialogService();
    }

    #endregion

    #region Developer Console

    partial void AfterPreviewKeyDown(KeyEventArgs e)
    {
        if (e.Handled || e.IsRepeat)
            return;
        if (_activeDialog is not null)
        {
            if (e.Key == Key.Escape)
            {
                _activeDialog.Complete(Core.Overlays.DialogResult.Cancel);
                e.Handled = true;
            }
            else if (e.Key == Key.F12)
            {
                e.Handled = true;
            }

            return;
        }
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
        if (before is null)
            return;
        Dispatcher.InvokeAsync(() =>
        {
            if (IsActive && before.TryGetTarget(out var previous) && previous.IsVisible &&
                previous.IsEnabled && GetWindow(previous) == this && !console.IsVisible &&
                (Keyboard.FocusedElement is null || Keyboard.FocusedElement == this ||
                 console is UIElement { IsKeyboardFocusWithin: true }))
                previous.Focus();
        }, System.Windows.Threading.DispatcherPriority.Input);
    }

    #endregion
}
