using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using Substrate.Core;
using Substrate.Core.Services;
using Substrate.PresentationFramework.Animation;
using Substrate.PresentationFramework.Properties;

namespace Substrate.PresentationFramework.Controls;

/// <summary>
/// Presents the current ViewModel of a navigation service
/// with optional animated navigation transitions.
/// </summary>
[TemplatePart(Name = PresenterPartName, Type = typeof(ContentPresenter))]
public class SubstrateNavigationHost :
    SubstrateContentControl,
    INavigationPresenter
{
    private const string PresenterPartName = "PART_Presenter";

    private ContentPresenter? _presenter;
    private INavigationService? _attachedService;
    private CancellationTokenSource? _transitionCancellation;

    #region Constructors

    static SubstrateNavigationHost()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(SubstrateNavigationHost),
            new FrameworkPropertyMetadata(
                typeof(SubstrateNavigationHost)));
    }

    /// <summary>Initializes the host and its presentation lifecycle.</summary>
    public SubstrateNavigationHost()
    {
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    #endregion

    #region Dependency Properties

    /// <summary>Identifies the <see cref="NavigationService"/> dependency property.</summary>
    public static readonly DependencyProperty NavigationServiceProperty =
        Property.Register<INavigationService, SubstrateNavigationHost>(
            defaultValue: null,
            callbacks: PropertyCallbacks.Changed);

    /// <summary>Identifies the <see cref="Transition"/> dependency property.</summary>
    public static readonly DependencyProperty TransitionProperty =
        Property.Register<NavigationTransition, SubstrateNavigationHost>(
            NavigationTransition.Fade);

    /// <summary>Identifies the <see cref="TransitionDuration"/> dependency property.</summary>
    public static readonly DependencyProperty TransitionDurationProperty =
        Property.Register<TimeSpan?, SubstrateNavigationHost>(null);

    /// <summary>Identifies the <see cref="TransitionDistance"/> dependency property.</summary>
    public static readonly DependencyProperty TransitionDistanceProperty =
        Property.Register<double, SubstrateNavigationHost>(30);

    /// <summary>Identifies the <see cref="TransitionEasing"/> dependency property.</summary>
    public static readonly DependencyProperty TransitionEasingProperty =
        Property.Register<IEasingFunction, SubstrateNavigationHost>(null);

    private static readonly DependencyPropertyKey IsTransitioningPropertyKey =
        Property.RegisterReadOnly<bool, SubstrateNavigationHost>(false);

    /// <summary>Identifies the <see cref="IsTransitioning"/> dependency property.</summary>
    public static readonly DependencyProperty IsTransitioningProperty =
        IsTransitioningPropertyKey.DependencyProperty;

    #endregion

    #region Properties

    /// <summary>Gets or sets the service whose current destination is displayed.</summary>
    public INavigationService? NavigationService
    {
        get => Get<INavigationService>();
        set => Set(value);
    }

    /// <summary>Selects the animation used between destinations.</summary>
    public NavigationTransition Transition
    {
        get => Get<NavigationTransition>();
        set => Set(value);
    }

    /// <summary>Overrides the default animation duration when supplied.</summary>
    public TimeSpan? TransitionDuration
    {
        get => Get<TimeSpan?>();
        set => Set(value);
    }

    /// <summary>Gets or sets the travel distance for slide transitions.</summary>
    public double TransitionDistance
    {
        get => Get<double>();
        set => Set(value);
    }

    /// <summary>Overrides the default easing function when supplied.</summary>
    public IEasingFunction? TransitionEasing
    {
        get => Get<IEasingFunction>();
        set => Set(value);
    }

    /// <summary>Indicates whether a navigation transition is running.</summary>
    public bool IsTransitioning
    {
        get => Get<bool>();
        private set => SetValue(IsTransitioningPropertyKey, value);
    }

    #endregion

    #region Control Lifecycle

    /// <inheritdoc/>
    public override void OnApplyTemplate()
    {
        CancelTransition();

        if (_presenter is not null)
            ResetPresentation(_presenter);

        base.OnApplyTemplate();

        _presenter =
            GetTemplateChild(PresenterPartName) as ContentPresenter;

        SynchronizeContent();
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        AttachService(NavigationService);
    }

    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        DetachService();
    }

    #endregion

    #region Service Integration

    private void OnNavigationServiceChanged(
        INavigationService? oldValue,
        INavigationService? newValue)
    {
        DetachService();

        if (IsLoaded)
            AttachService(newValue);
        else
            SynchronizeContent();
    }

    /// <summary>
    /// Attaches this host to the specified navigation service.
    /// </summary>
    private void AttachService(INavigationService? service)
    {
        if (DesignerProperties.GetIsInDesignMode(this))
            return;

        if (ReferenceEquals(_attachedService, service))
        {
            SynchronizeContent();
            return;
        }

        DetachService();

        if (service is null)
        {
            SynchronizeContent();
            return;
        }

        service.AttachPresenter(this);

        _attachedService = service;

        service.PropertyChanged += OnServicePropertyChanged;

        SynchronizeContent();
    }

    /// <summary>
    /// Releases the current service and cancels active transitions.
    /// </summary>
    private void DetachService()
    {
        var service = _attachedService;

        _attachedService = null;

        if (service is not null)
        {
            service.PropertyChanged -= OnServicePropertyChanged;
            service.DetachPresenter(this);
        }

        CancelTransition();

        if (_presenter is not null)
            ResetPresentation(_presenter);
    }

    private void OnServicePropertyChanged(
        object? sender,
        PropertyChangedEventArgs e)
    {
        if (!ReferenceEquals(sender, _attachedService))
            return;

        if (e.PropertyName == nameof(INavigationService.CurrentViewModel)
            || string.IsNullOrEmpty(e.PropertyName))
        {
            // During a managed transition, the presentation lifecycle
            // controls when the displayed content is replaced.
            if (!IsTransitioning)
                SynchronizeContent();
        }
    }

    /// <summary>
    /// Synchronizes the displayed content with the navigation service.
    /// </summary>
    private void SynchronizeContent()
    {
        if (DesignerProperties.GetIsInDesignMode(this))
            return;

        SetCurrentValue(
            ContentProperty,
            NavigationService?.CurrentViewModel);

        if (_presenter is not null)
            ResetPresentation(_presenter);
    }

    #endregion

    #region Presentation Lifecycle

    /// <summary>
    /// Animates the outgoing content before navigation changes.
    /// </summary>
    public async Task OnNavigatingAsync(
        NavigationEntry? source,
        NavigationEntry destination,
        NavigationMode mode)
    {
        if (_attachedService is null)
            return;

        var cancellation = BeginTransition();
        var presenter = _presenter;

        IsTransitioning = true;

        try
        {
            if (source is not null && presenter is not null)
            {
                await AnimateOutgoingAsync(
                    presenter,
                    cancellation.Token);
            }
        }
        catch (OperationCanceledException)
            when (cancellation.IsCancellationRequested)
        {
            // Presentation was interrupted by a host lifecycle change.
        }
    }

    /// <summary>
    /// Presents and animates the destination ViewModel.
    /// </summary>
    public async Task OnNavigatedAsync(
        NavigationEntry? source,
        NavigationEntry destination,
        NavigationMode mode)
    {
        if (_attachedService is null)
            return;

        var cancellation =
            _transitionCancellation ?? BeginTransition();

        var presenter = _presenter;

        IsTransitioning = true;

        try
        {
            if (presenter is not null)
                ResetPresentation(presenter);

            SetCurrentValue(
                ContentProperty,
                destination.ViewModel);

            if (presenter is not null)
            {
                await AnimateIncomingAsync(
                    presenter,
                    cancellation.Token);
            }
        }
        catch (OperationCanceledException)
            when (cancellation.IsCancellationRequested)
        {
            // Presentation was interrupted by a host lifecycle change.
        }
        finally
        {
            if (ReferenceEquals(
                _transitionCancellation,
                cancellation))
            {
                CompleteTransition(cancellation);
            }
        }
    }

    /// <summary>
    /// Restores the original presentation following failed navigation.
    /// </summary>
    public Task OnNavigationFailedAsync(
        NavigationEntry? source,
        NavigationEntry destination,
        NavigationMode mode)
    {
        CancelTransition();

        SynchronizeContent();

        return Task.CompletedTask;
    }

    #endregion

    #region Transition Management

    private CancellationTokenSource BeginTransition()
    {
        CancelTransition();

        _transitionCancellation = new CancellationTokenSource();

        return _transitionCancellation;
    }

    private void CompleteTransition(
        CancellationTokenSource cancellation)
    {
        if (!ReferenceEquals(
            _transitionCancellation,
            cancellation))
            return;

        _transitionCancellation = null;

        cancellation.Dispose();

        if (_presenter is not null)
            ResetPresentation(_presenter);

        IsTransitioning = false;
    }

    private void CancelTransition()
    {
        var cancellation = _transitionCancellation;

        _transitionCancellation = null;

        if (cancellation is not null)
        {
            cancellation.Cancel();
            cancellation.Dispose();
        }

        IsTransitioning = false;
    }

    /// <summary>
    /// Restores the internal presentation surface to its normal state.
    /// </summary>
    private static void ResetPresentation(ContentPresenter presenter)
    {
        presenter.ApplyAnimationClock(
            UIElement.OpacityProperty,
            null);

        presenter.SetCurrentValue(
            UIElement.OpacityProperty,
            1.0);

        presenter.SetCurrentValue(
            UIElement.RenderTransformProperty,
            new TransformGroup());
    }

    #endregion

    #region Outgoing Animations

    private Task AnimateOutgoingAsync(
        ContentPresenter presenter,
        CancellationToken cancellationToken)
    {
        var duration = TransitionDuration;
        var easing = TransitionEasing;
        var distance = TransitionDistance;

        return Transition switch
        {
            NavigationTransition.None =>
                Task.CompletedTask,

            NavigationTransition.Fade =>
                presenter.FadeOutAsync(
                    duration, easing, cancellationToken),

            NavigationTransition.SlideLeft =>
                presenter.SlideOutAsync(
                    SlideDirection.Left,
                    distance, duration, easing, cancellationToken),

            NavigationTransition.SlideRight =>
                presenter.SlideOutAsync(
                    SlideDirection.Right,
                    distance, duration, easing, cancellationToken),

            NavigationTransition.SlideUp =>
                presenter.SlideOutAsync(
                    SlideDirection.Up,
                    distance, duration, easing, cancellationToken),

            NavigationTransition.SlideDown =>
                presenter.SlideOutAsync(
                    SlideDirection.Down,
                    distance, duration, easing, cancellationToken),

            NavigationTransition.FadeSlideLeft =>
                presenter.FadeSlideOutAsync(
                    SlideDirection.Left,
                    distance, duration, easing, cancellationToken),

            NavigationTransition.FadeSlideRight =>
                presenter.FadeSlideOutAsync(
                    SlideDirection.Right,
                    distance, duration, easing, cancellationToken),

            NavigationTransition.FadeSlideUp =>
                presenter.FadeSlideOutAsync(
                    SlideDirection.Up,
                    distance, duration, easing, cancellationToken),

            NavigationTransition.FadeSlideDown =>
                presenter.FadeSlideOutAsync(
                    SlideDirection.Down,
                    distance, duration, easing, cancellationToken),

            NavigationTransition.Zoom =>
                presenter.ZoomOutAsync(
                    0.85, duration, easing, cancellationToken),

            _ => throw new ArgumentOutOfRangeException(
                nameof(Transition))
        };
    }

    #endregion

    #region Incoming Animations

    private Task AnimateIncomingAsync(
        ContentPresenter presenter,
        CancellationToken cancellationToken)
    {
        var duration = TransitionDuration;
        var easing = TransitionEasing;
        var distance = TransitionDistance;

        return Transition switch
        {
            NavigationTransition.None =>
                Task.CompletedTask,

            NavigationTransition.Fade =>
                presenter.AnimateAsync(
                    UIElement.OpacityProperty,
                    to: 1,
                    from: 0,
                    duration: duration,
                    easing: easing,
                    cancellationToken: cancellationToken),

            NavigationTransition.SlideLeft =>
                presenter.SlideInAsync(
                    SlideDirection.Right,
                    distance, duration, easing, cancellationToken),

            NavigationTransition.SlideRight =>
                presenter.SlideInAsync(
                    SlideDirection.Left,
                    distance, duration, easing, cancellationToken),

            NavigationTransition.SlideUp =>
                presenter.SlideInAsync(
                    SlideDirection.Down,
                    distance, duration, easing, cancellationToken),

            NavigationTransition.SlideDown =>
                presenter.SlideInAsync(
                    SlideDirection.Up,
                    distance, duration, easing, cancellationToken),

            NavigationTransition.FadeSlideLeft =>
                presenter.FadeSlideInAsync(
                    SlideDirection.Right,
                    distance, duration, easing, cancellationToken),

            NavigationTransition.FadeSlideRight =>
                presenter.FadeSlideInAsync(
                    SlideDirection.Left,
                    distance, duration, easing, cancellationToken),

            NavigationTransition.FadeSlideUp =>
                presenter.FadeSlideInAsync(
                    SlideDirection.Down,
                    distance, duration, easing, cancellationToken),

            NavigationTransition.FadeSlideDown =>
                presenter.FadeSlideInAsync(
                    SlideDirection.Up,
                    distance, duration, easing, cancellationToken),

            NavigationTransition.Zoom =>
                presenter.ZoomInAsync(
                    0.85, duration, easing, cancellationToken),

            _ => throw new ArgumentOutOfRangeException(
                nameof(Transition))
        };
    }

    #endregion
}
