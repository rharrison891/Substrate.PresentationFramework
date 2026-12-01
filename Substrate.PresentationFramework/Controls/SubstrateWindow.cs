using Substrate.PresentationFramework.Properties;
using System.Windows;
using System.Windows.Input;
using System.Windows.Shell;

namespace Substrate.PresentationFramework.Controls;
/// <summary>Handwritten extension point for future window functionality.</summary>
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
        WindowChrome.SetWindowChrome(this, new()
        {
            CaptionHeight = 30d,
            ResizeBorderThickness = BorderThickness,
            GlassFrameThickness = new(0),
            CornerRadius = CornerRadius,
        });
    }

    public static DependencyProperty LeftTitleBarContentProperty = Property.Register<object, SubstrateWindow>();
    public static DependencyProperty LeftTitleBarContentTemplateProperty = Property.Register<DataTemplate, SubstrateWindow>();
    public static DependencyProperty RightTitleBarContentProperty = Property.Register<object, SubstrateWindow>();
    public static DependencyProperty RightTitleBarContentTemplateProperty = Property.Register<DataTemplate, SubstrateWindow>();
    public object? LeftTitleBarContent { get => Get<object>(); set => Set(value); }
    public DataTemplate? LeftTitleBarContentTemplate { get => Get<DataTemplate>(); set => Set(value); }
    public object? RightTitleBarContent { get => Get<object>(); set => Set(value); }
    public DataTemplate? RightTitleBarContentTemplate { get => Get<DataTemplate>(); set => Set(value); }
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
    public static DependencyProperty LeftTitleBarContentProperty = Property.Register<object, SubstrateTitleBar>();
    public static DependencyProperty LeftTitleBarContentTemplateProperty = Property.Register<DataTemplate, SubstrateTitleBar>();
    public static DependencyProperty RightTitleBarContentProperty = Property.Register<object, SubstrateTitleBar>();
    public static DependencyProperty RightTitleBarContentTemplateProperty = Property.Register<DataTemplate, SubstrateTitleBar>();
    public static DependencyProperty WindowStateProperty = Property.Register<WindowState, SubstrateTitleBar>();

    public string? Title { get => Get<string>(); set => Set(value); }
    public object? LeftTitleBarContent{ get => Get<object>(); set => Set(value); }
    public DataTemplate? LeftTitleBarContentTemplate{ get => Get<DataTemplate>(); set => Set(value); }
    public object? RightTitleBarContent{ get => Get<object>(); set => Set(value); }
    public DataTemplate? RightTitleBarContentTemplate { get => Get<DataTemplate>(); set => Set(value); }
    public WindowState WindowState { get => Get<WindowState>(); set => Set(value); }
}
