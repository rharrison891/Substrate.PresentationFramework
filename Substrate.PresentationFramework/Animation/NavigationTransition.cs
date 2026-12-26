namespace Substrate.PresentationFramework.Animation;

/// <summary>Specifies how the host animates a change of destination.</summary>
public enum NavigationTransition
{
    /// <summary>Changes content without animation.</summary>
    None,
    /// <summary>Fades between destinations.</summary>
    Fade,
    /// <summary>Slides left.</summary>
    SlideLeft,
    /// <summary>Slides right.</summary>
    SlideRight,
    /// <summary>Slides up.</summary>
    SlideUp,
    /// <summary>Slides down.</summary>
    SlideDown,
    /// <summary>Combines a fade with a slide left.</summary>
    FadeSlideLeft,
    /// <summary>Combines a fade with a slide right.</summary>
    FadeSlideRight,
    /// <summary>Combines a fade with a slide up.</summary>
    FadeSlideUp,
    /// <summary>Combines a fade with a slide down.</summary>
    FadeSlideDown,
    /// <summary>Scales content during the transition.</summary>
    Zoom
}
