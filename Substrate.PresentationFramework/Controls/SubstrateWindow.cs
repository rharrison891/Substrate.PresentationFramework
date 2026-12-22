using Substrate.Core.Overlays;
using Substrate.PresentationFramework.Properties;
using Substrate.PresentationFramework.Themes;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Shell;

namespace Substrate.PresentationFramework.Controls;



/// <summary>WPF window with custom chrome and an optional window-scoped overlay service.</summary>
public partial class SubstrateWindow
{
    static SubstrateWindow()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(SubstrateWindow),
            new FrameworkPropertyMetadata(typeof(SubstrateWindow)));
    }
    public SubstrateWindow()
    {
        var chrome = new WindowChrome
        {
            CaptionHeight = 30d,
            GlassFrameThickness = new(0)
        };
        BindingOperations.SetBinding(chrome, WindowChrome.CornerRadiusProperty,
            new Binding(nameof(CornerRadius)) { Source = this, Mode = BindingMode.OneWay });
        WindowChrome.SetWindowChrome(this, chrome);
        InitializeOverlays();
    }
    public SubstrateWindow(
        IOverlayService overlayService,
        IEnumerable<IOverlayable> overlays,
        IDeveloperConsole? developerConsole = null)
        : this()
    {
        ConfigureOverlays(
            overlayService,
            overlays,
            developerConsole);
    }

    public static DependencyProperty ShowThemeSwitchProperty = Property.Register<bool, SubstrateWindow>(false);
    public static DependencyProperty LeftTitleBarContentProperty = Property.Register<object, SubstrateWindow>();
    public static DependencyProperty LeftTitleBarContentTemplateProperty = Property.Register<DataTemplate, SubstrateWindow>();
    public static DependencyProperty RightTitleBarContentProperty = Property.Register<object, SubstrateWindow>();
    public static DependencyProperty RightTitleBarContentTemplateProperty = Property.Register<DataTemplate, SubstrateWindow>();

    public bool ShowThemeSwitch { get => Get<bool>(); set => Set(value); }
    public object? LeftTitleBarContent { get => Get<object>(); set => Set(value); }
    public DataTemplate? LeftTitleBarContentTemplate { get => Get<DataTemplate>(); set => Set(value); }
    public object? RightTitleBarContent { get => Get<object>(); set => Set(value); }
    public DataTemplate? RightTitleBarContentTemplate { get => Get<DataTemplate>(); set => Set(value); }

    partial void BeforeApplyTemplate();
    partial void AfterApplyTemplate();

    public override void OnApplyTemplate()
    {
        BeforeApplyTemplate();
        base.OnApplyTemplate();
        AfterApplyTemplate();
    }
    partial void AfterPreviewKeyDown(KeyEventArgs e);
    protected override void OnPreviewKeyDown(KeyEventArgs e)
    {
        base.OnPreviewKeyDown(e);
        AfterPreviewKeyDown(e);
    }

    #region ToastHost
    public void ShowToast(
        string message,
        NotificationSeverity severity = NotificationSeverity.Information,
        string title = "",
        TimeSpan? duration = null)
    {
        if (GetTemplateChild("PART_ToastHost")
            is SubstrateToastHost host)
        {
            host.Show(message, severity, title, duration);
        }
    }
    #endregion
}

public partial class SubstrateTitleBar : SubstrateControl
{
    static SubstrateTitleBar()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(SubstrateTitleBar),
            new FrameworkPropertyMetadata(typeof(SubstrateTitleBar)));
    }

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
    public static DependencyProperty TitleProperty = Property.Register<string, SubstrateTitleBar>();
    public static DependencyProperty ShowThemeSwitchProperty = Property.Register<bool, SubstrateTitleBar>(false);
    public static DependencyProperty LeftTitleBarContentProperty = Property.Register<object, SubstrateTitleBar>();
    public static DependencyProperty LeftTitleBarContentTemplateProperty = Property.Register<DataTemplate, SubstrateTitleBar>();
    public static DependencyProperty RightTitleBarContentProperty = Property.Register<object, SubstrateTitleBar>();
    public static DependencyProperty RightTitleBarContentTemplateProperty = Property.Register<DataTemplate, SubstrateTitleBar>();
    public static DependencyProperty WindowStateProperty = Property.Register<WindowState, SubstrateTitleBar>();
    public static readonly DependencyProperty ThemesProperty = Property.Register<ReadOnlyObservableCollection<Theme>, SubstrateTitleBar>();
    public static readonly DependencyProperty SelectedThemeProperty = Property.Register<Theme, SubstrateTitleBar>(callbacks: Core.PropertyCallbacks.Changed);


    public ReadOnlyObservableCollection<Theme> Themes { get => Get<ReadOnlyObservableCollection<Theme>>(); private set => Set(value); }
    public Theme? SelectedTheme { get => Get<Theme>(); set => Set(value); }
    public string? Title { get => Get<string>(); set => Set(value); }
    public bool ShowThemeSwitch { get => Get<bool>(); set => Set(value); }
    public object? LeftTitleBarContent { get => Get<object>(); set => Set(value); }
    public DataTemplate? LeftTitleBarContentTemplate { get => Get<DataTemplate>(); set => Set(value); }
    public object? RightTitleBarContent { get => Get<object>(); set => Set(value); }
    public DataTemplate? RightTitleBarContentTemplate { get => Get<DataTemplate>(); set => Set(value); }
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
