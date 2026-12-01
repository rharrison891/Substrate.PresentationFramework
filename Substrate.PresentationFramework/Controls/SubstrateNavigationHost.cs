using Substrate.Core.Services;
using Substrate.PresentationFramework.Animation;
using Substrate.PresentationFramework.Properties;
using System.Windows;
using System.Windows.Media.Animation;

namespace Substrate.PresentationFramework.Controls;

public class SubstrateNavigationHost : SubstrateContentControl
{
    // Navigation service integration
    // Transition management
    // Presentation lifecycle
    #region DependencyProperties
    public static readonly DependencyProperty NavigationServiceProperty = Property.Register<INavigationService, SubstrateNavigationHost>(null);
    public static readonly DependencyProperty TransitionProperty = Property.Register<NavigationTransition, SubstrateNavigationHost>(NavigationTransition.Fade, callbacks: Core.PropertyCallbacks.Changed);
    public static readonly DependencyProperty TransitionDurationProperty = Property.Register<TimeSpan?, SubstrateNavigationHost>(null);
    public static readonly DependencyProperty TransitionDistanceProperty = Property.Register<double, SubstrateNavigationHost>(30);
    public static readonly DependencyProperty TransitionEasingProperty = Property.Register<IEasingFunction, SubstrateNavigationHost>(null);
    private static readonly DependencyPropertyKey IsTransitioningPropertyKey = Property.RegisterReadOnly<bool, SubstrateNavigationHost>(false);
    public static readonly DependencyProperty IsTransitioningProperty = IsTransitioningPropertyKey.DependencyProperty;

    public NavigationService? NavigationService { get => Get<NavigationService>(); set => Set(value); }
    public NavigationTransition Transition { get => Get<NavigationTransition>(); set => Set(value); }
    public TimeSpan? TransitionDuration { get => Get<TimeSpan?>(); set => Set(value); }
    public double TransitionDistance { get => Get<double>(); set => Set(value); }
    public IEasingFunction? TransitionEasing { get => Get<IEasingFunction>(); set => Set(value); }
    public bool IsTransitioning { get => Get<bool>(); private set => SetValue(IsTransitioningPropertyKey, value); }

    #endregion
    
    #region Service Integration

    public void OnNavigationServiceChanged(INavigationService? oldValue, INavigationService? newValue)
    {

    }
    #endregion

    #region Presentation Lifecycle
    
    #endregion

    #region Transitions

    #endregion
}
