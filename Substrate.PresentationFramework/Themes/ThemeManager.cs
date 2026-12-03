using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace Substrate.PresentationFramework.Themes;

/// <summary>
/// Manages application-wide theme resources.
/// </summary>
public static class ThemeManager
{
    #region Fields

    private static ResourceDictionary? _currentDictionary;

    private static readonly ObservableCollection<Theme> _themes =
    [
        Theme.Default,
        Theme.Light,
        Theme.Dark,
        Theme.Spring,
        Theme.Summer,
        Theme.Autumn,
        Theme.Winter
    ];

    #endregion

    #region Properties

    /// <summary>
    /// Gets the currently applied theme.
    /// </summary>
    public static Theme? CurrentTheme { get; private set; }

    /// <summary>
    /// Gets whether a theme has been applied.
    /// </summary>
    public static bool IsInitialized => _currentDictionary is not null;

    /// <summary>
    /// Gets the available registered themes.
    /// </summary>
    public static ReadOnlyObservableCollection<Theme> Themes { get; }
        = new(_themes);

    #endregion

    #region Events

    /// <summary>
    /// Occurs after a theme has been successfully applied.
    /// </summary>
    public static event EventHandler<ThemeChangedEventArgs>? ThemeChanged;

    #endregion

    #region Initialization

    /// <summary>
    /// Initializes the theme manager with the specified theme.
    /// </summary>
    public static void Initialize(Theme? theme = null)
    {
        LoadThemeMetadata();
        Apply(theme ?? Theme.Default);
    }

    #endregion

    #region Theme Management

    /// <summary>
    /// Registers a custom theme.
    /// </summary>
    public static void Register(Theme theme)
    {
        ArgumentNullException.ThrowIfNull(theme);

        GetApplication().Dispatcher.VerifyAccess();

        if (Find(theme.Name) is not null)
            throw new InvalidOperationException(
                $"A theme named '{theme.Name}' is already registered.");

        theme.LoadMetadata();

        _themes.Add(theme);
    }

    private static void LoadThemeMetadata()
    {
        GetApplication().Dispatcher.VerifyAccess();

        foreach (var theme in _themes)
            theme.LoadMetadata();
    }

    /// <summary>
    /// Finds a registered theme by name.
    /// </summary>
    public static Theme? Find(string name)
    {
        return _themes.FirstOrDefault(
            theme => string.Equals(
                theme.Name,
                name,
                StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Applies a registered theme by name.
    /// </summary>
    public static void Apply(string name)
    {
        var dispatcher = GetApplication().Dispatcher;
        if (!dispatcher.CheckAccess())
        {
            dispatcher.Invoke(() => Apply(name));
            return;
        }

        var theme = Find(name)
            ?? throw new ArgumentException(
                $"Theme '{name}' was not found.",
                nameof(name));

        Apply(theme);
    }

    /// <summary>
    /// Applies the specified theme to the application.
    /// </summary>
    public static void Apply(Theme theme)
    {
        ArgumentNullException.ThrowIfNull(theme);

        var application = GetApplication();

        if (!application.Dispatcher.CheckAccess())
        {
            application.Dispatcher.Invoke(() => Apply(theme));
            return;
        }

        var dictionaries =
            application.Resources.MergedDictionaries;

        var index = _currentDictionary is null
            ? -1
            : dictionaries.IndexOf(_currentDictionary);

        if (ReferenceEquals(CurrentTheme, theme) && index >= 0)
            return;

        // Load the new dictionary before modifying existing resources.
        // If loading fails, the current theme remains intact.

        var dictionary = new ResourceDictionary
        {
            Source = theme.ResourceDictionaryUri
        };

        theme.LoadMetadata(dictionary);
        var previousTheme = CurrentTheme;

        if (index >= 0)
        {
            dictionaries[index] = dictionary;
        }
        else
        {
            dictionaries.Add(dictionary);
        }

        _currentDictionary = dictionary;

        CurrentTheme = theme;

        ThemeChanged?.Invoke(
            null,
            new ThemeChangedEventArgs(previousTheme, theme));
    }

    /// <summary>
    /// Restores the default theme.
    /// </summary>
    public static void Reset()
    {
        Apply(Theme.Default);
    }

    #endregion

    #region Helpers

    private static Application GetApplication()
    {
        return Application.Current
            ?? throw new InvalidOperationException(
                "A WPF application must exist before managing themes.");
    }

    #endregion
}