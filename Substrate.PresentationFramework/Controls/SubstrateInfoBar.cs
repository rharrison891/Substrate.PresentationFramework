using Substrate.Core.Overlays;
using Substrate.PresentationFramework.Properties;
using System.Windows;
using System.Windows.Controls.Primitives;

namespace Substrate.PresentationFramework.Controls;

[TemplatePart(Name = PartClose, Type = typeof(ButtonBase))]
public class SubstrateInfoBar : SubstrateContentControl
{
    #region Constants

    private const string PartClose = "PART_Close";

    #endregion

    #region Fields

    private ButtonBase? _closeButton;

    #endregion

    #region Constructors

    static SubstrateInfoBar()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(SubstrateInfoBar),
            new FrameworkPropertyMetadata(
                typeof(SubstrateInfoBar)));
    }

    #endregion

    #region Dependency Properties

    public static readonly DependencyProperty TitleProperty =
        Property.Register<string, SubstrateInfoBar>(
            defaultValue: string.Empty);

    public static readonly DependencyProperty SeverityProperty =
        Property.Register<NotificationSeverity, SubstrateInfoBar>(
            defaultValue: NotificationSeverity.Information);

    public static readonly DependencyProperty CanCloseProperty =
        Property.Register<bool, SubstrateInfoBar>(
            defaultValue: true);

    public static readonly DependencyProperty IsOpenProperty =
        Property.Register<bool, SubstrateInfoBar>(
            defaultValue: true);

    #endregion

    #region Properties

    public string Title
    {
        get => Get<string>();
        set => Set(value);
    }

    public NotificationSeverity Severity
    {
        get => Get<NotificationSeverity>();
        set => Set(value);
    }

    public bool CanClose
    {
        get => Get<bool>();
        set => Set(value);
    }

    public bool IsOpen
    {
        get => Get<bool>();
        set => Set(value);
    }

    #endregion

    #region Template

    public override void OnApplyTemplate()
    {
        if (_closeButton is not null)
            _closeButton.Click -= OnClose;

        base.OnApplyTemplate();

        _closeButton = GetTemplateChild(PartClose) as ButtonBase;

        if (_closeButton is not null)
            _closeButton.Click += OnClose;
    }

    private void OnClose(object sender, RoutedEventArgs e)
    {
        if (CanClose)
            SetCurrentValue(IsOpenProperty, false);
    }

    #endregion
}