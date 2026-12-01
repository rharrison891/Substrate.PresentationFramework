namespace Substrate.PresentationFramework.Themes;

public sealed class ThemeChangedEventArgs : EventArgs
{
    public Theme? PreviousTheme { get; }

    public Theme CurrentTheme { get; }

    public ThemeChangedEventArgs(
        Theme? previousTheme,
        Theme currentTheme)
    {
        PreviousTheme = previousTheme;
        CurrentTheme = currentTheme;
    }
}