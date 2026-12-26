namespace Substrate.PresentationFramework.Themes;

/// <summary>Describes a change of active theme.</summary>
public sealed class ThemeChangedEventArgs : EventArgs
{
    /// <summary>Gets the previously active theme.</summary>
    public Theme? PreviousTheme { get; }

    /// <summary>Gets the newly active theme.</summary>
    public Theme CurrentTheme { get; }

    /// <summary>Captures the themes before and after the change.</summary>
    public ThemeChangedEventArgs(
        Theme? previousTheme,
        Theme currentTheme)
    {
        PreviousTheme = previousTheme;
        CurrentTheme = currentTheme;
    }
}
