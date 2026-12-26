namespace Substrate.Core.Services;

/// <summary>Identifies the navigation operation being presented.</summary>
public enum NavigationMode
{
    /// <summary>Visits a new destination.</summary>
    New,
    /// <summary>Revisits an entry from the back history.</summary>
    Back,
    /// <summary>Revisits an entry from the forward history.</summary>
    Forward,
    /// <summary>Repeats the lifecycle of the current entry.</summary>
    Refresh,
    /// <summary>Substitutes a destination without adding the current entry to history.</summary>
    Replace
}
