using Substrate.PresentationFramework.Properties;
using Substrate.PresentationFramework.Themes;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace Substrate.PresentationFramework.Controls;

/// <summary>Displays a window caption, optional content and theme selector.</summary>
public partial class SubstrateTitleBar : SubstrateControl
{
    static SubstrateTitleBar()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(SubstrateTitleBar),
            new FrameworkPropertyMetadata(typeof(SubstrateTitleBar)));
    }

    /// <summary>Initializes theme selection for the title bar.</summary>
    public SubstrateTitleBar()
    {
        CommandBindings.AddRange(new CommandBinding[]
        {
            new(SystemCommands.MinimizeWindowCommand, OnMinimizeWindow),
            new(SystemCommands.MaximizeWindowCommand, OnMaximizeWindow),
            new(SystemCommands.RestoreWindowCommand, OnRestoreWindow),
            new(SystemCommands.CloseWindowCommand, OnCloseWindow)
        });

        Themes = ThemeManager.Themes;

        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    private void OnMinimizeWindow(object sender, ExecutedRoutedEventArgs e)
    {
        if (Window.GetWindow(this) is Window window)
            SystemCommands.MinimizeWindow(window);
    }

    private void OnMaximizeWindow(object sender, ExecutedRoutedEventArgs e)
    {
        if (Window.GetWindow(this) is Window window)
            SystemCommands.MaximizeWindow(window);
    }

    private void OnRestoreWindow(object sender, ExecutedRoutedEventArgs e)
    {
        if (Window.GetWindow(this) is Window window)
            SystemCommands.RestoreWindow(window);
    }

    private void OnCloseWindow(object sender, ExecutedRoutedEventArgs e)
    {
        if (Window.GetWindow(this) is Window window)
            SystemCommands.CloseWindow(window);
    }

    /// <summary>Identifies the <see cref="Title"/> dependency property.</summary>
    public static DependencyProperty TitleProperty = Property.Register<string, SubstrateTitleBar>();

    /// <summary>Identifies the <see cref="ShowThemeSwitch"/> dependency property.</summary>
    public static DependencyProperty ShowThemeSwitchProperty = Property.Register<bool, SubstrateTitleBar>(false);

    /// <summary>Identifies the <see cref="LeftTitleBarContent"/> dependency property.</summary>
    public static DependencyProperty LeftTitleBarContentProperty = Property.Register<object, SubstrateTitleBar>();

    /// <summary>Identifies the <see cref="LeftTitleBarContentTemplate"/> dependency property.</summary>
    public static DependencyProperty LeftTitleBarContentTemplateProperty = Property.Register<DataTemplate, SubstrateTitleBar>();

    /// <summary>Identifies the <see cref="RightTitleBarContent"/> dependency property.</summary>
    public static DependencyProperty RightTitleBarContentProperty = Property.Register<object, SubstrateTitleBar>();

    /// <summary>Identifies the <see cref="RightTitleBarContentTemplate"/> dependency property.</summary>
    public static DependencyProperty RightTitleBarContentTemplateProperty = Property.Register<DataTemplate, SubstrateTitleBar>();

    /// <summary>Identifies the <see cref="WindowState"/> dependency property.</summary>
    public static DependencyProperty WindowStateProperty = Property.Register<WindowState, SubstrateTitleBar>();

    /// <summary>Identifies the <see cref="Themes"/> dependency property.</summary>
    public static readonly DependencyProperty ThemesProperty = Property.Register<ReadOnlyObservableCollection<Theme>, SubstrateTitleBar>();

    /// <summary>Identifies the <see cref="SelectedTheme"/> dependency property.</summary>
    public static readonly DependencyProperty SelectedThemeProperty = Property.Register<Theme, SubstrateTitleBar>(callbacks: Core.PropertyCallbacks.Changed);


    /// <summary>Gets the themes available for selection.</summary>
    public ReadOnlyObservableCollection<Theme> Themes { get => Get<ReadOnlyObservableCollection<Theme>>(); private set => Set(value); }

    /// <summary>Gets or sets the theme selected in the title bar.</summary>
    public Theme? SelectedTheme { get => Get<Theme>(); set => Set(value); }

    /// <summary>Gets or sets the window caption.</summary>
    public string? Title { get => Get<string>(); set => Set(value); }

    /// <summary>Controls visibility of the theme selector.</summary>
    public bool ShowThemeSwitch { get => Get<bool>(); set => Set(value); }

    /// <summary>Content on the left side of the title bar.</summary>
    public object? LeftTitleBarContent { get => Get<object>(); set => Set(value); }

    /// <summary>Template for the left title bar content.</summary>
    public DataTemplate? LeftTitleBarContentTemplate { get => Get<DataTemplate>(); set => Set(value); }

    /// <summary>Content on the right side of the title bar.</summary>
    public object? RightTitleBarContent { get => Get<object>(); set => Set(value); }

    /// <summary>Template for the right title bar content.</summary>
    public DataTemplate? RightTitleBarContentTemplate { get => Get<DataTemplate>(); set => Set(value); }

    /// <summary>Gets or sets the window state reflected by the title bar.</summary>
    public WindowState WindowState { get => Get<WindowState>(); set => Set(value); }

    #region Theme Management

    private bool _isSynchronizingTheme;

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        if (System.ComponentModel.DesignerProperties.GetIsInDesignMode(this))
            return;

        ThemeManager.ThemeChanged -= OnThemeChanged;
        ThemeManager.ThemeChanged += OnThemeChanged;

        SynchronizeTheme(ThemeManager.CurrentTheme);
    }

    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        ThemeManager.ThemeChanged -= OnThemeChanged;
    }

    private void OnThemeChanged(
        object? sender,
        ThemeChangedEventArgs e)
    {
        SynchronizeTheme(e.CurrentTheme);
    }

    private void SynchronizeTheme(Theme? theme)
    {
        _isSynchronizingTheme = true;

        try
        {
            SetCurrentValue(SelectedThemeProperty, theme);
        }
        finally
        {
            _isSynchronizingTheme = false;
        }
    }

    /// <summary>Handles a change in the selected theme.</summary>
    public void OnSelectedThemeChanged(
        Theme? oldValue,
        Theme? newValue)
    {
        if (_isSynchronizingTheme || newValue is null || System.ComponentModel.DesignerProperties.GetIsInDesignMode(this))
            return;

        if (ReferenceEquals(ThemeManager.CurrentTheme, newValue))
            return;

        try
        {
            ThemeManager.Apply(newValue);
        }
        catch
        {
            SynchronizeTheme(ThemeManager.CurrentTheme);
            throw;
        }
    }

    #endregion
}
