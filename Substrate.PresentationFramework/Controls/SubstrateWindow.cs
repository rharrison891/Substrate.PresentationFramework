using Substrate.Core.Overlays;
using Substrate.PresentationFramework.Properties;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Shell;

namespace Substrate.PresentationFramework.Controls;

/// <remarks>WPF window with custom chrome and an optional window-scoped overlay service.</remarks>
public partial class SubstrateWindow
{
    static SubstrateWindow()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(SubstrateWindow),
            new FrameworkPropertyMetadata(typeof(SubstrateWindow)));
    }

    /// <summary>Initializes custom window chrome.</summary>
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

    /// <summary>Initializes the window with the supplied overlay service, overlays and optional developer console.</summary>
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

    /// <summary>Identifies the <see cref="ShowThemeSwitch"/> dependency property.</summary>
    public static DependencyProperty ShowThemeSwitchProperty = Property.Register<bool, SubstrateWindow>(false);

    /// <summary>Identifies the <see cref="LeftTitleBarContent"/> dependency property.</summary>
    public static DependencyProperty LeftTitleBarContentProperty = Property.Register<object, SubstrateWindow>();

    /// <summary>Identifies the <see cref="LeftTitleBarContentTemplate"/> dependency property.</summary>
    public static DependencyProperty LeftTitleBarContentTemplateProperty = Property.Register<DataTemplate, SubstrateWindow>();

    /// <summary>Identifies the <see cref="RightTitleBarContent"/> dependency property.</summary>
    public static DependencyProperty RightTitleBarContentProperty = Property.Register<object, SubstrateWindow>();

    /// <summary>Identifies the <see cref="RightTitleBarContentTemplate"/> dependency property.</summary>
    public static DependencyProperty RightTitleBarContentTemplateProperty = Property.Register<DataTemplate, SubstrateWindow>();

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

    partial void BeforeApplyTemplate();
    partial void AfterApplyTemplate();

    /// <inheritdoc/>
    public override void OnApplyTemplate()
    {
        BeforeApplyTemplate();
        base.OnApplyTemplate();
        AfterApplyTemplate();
    }

    partial void AfterPreviewKeyDown(KeyEventArgs e);

    /// <inheritdoc/>
    protected override void OnPreviewKeyDown(KeyEventArgs e)
    {
        base.OnPreviewKeyDown(e);
        AfterPreviewKeyDown(e);
    }

    /// <summary>Shows a temporary notification if the template supplies a toast host.</summary>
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
}
