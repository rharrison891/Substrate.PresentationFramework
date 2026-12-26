using Substrate.Core.Overlays;
using Substrate.PresentationFramework.Properties;
using System.Windows;
using System.Windows.Controls.Primitives;

namespace Substrate.PresentationFramework.Controls;

/// <summary>Displays a notification with an optional close button.</summary>
[TemplatePart(Name = PartClose, Type = typeof(ButtonBase))]
public class SubstrateInfoBar : SubstrateContentControl
{
    private const string PartClose = "PART_Close";

    private ButtonBase? _closeButton;

    static SubstrateInfoBar()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(SubstrateInfoBar),
            new FrameworkPropertyMetadata(
                typeof(SubstrateInfoBar)));
    }

    #region Dependency Properties

    /// <summary>Identifies the <see cref="Title"/> dependency property.</summary>
    public static readonly DependencyProperty TitleProperty =
        Property.Register<string, SubstrateInfoBar>(
            defaultValue: string.Empty);

    /// <summary>Identifies the <see cref="Severity"/> dependency property.</summary>
    public static readonly DependencyProperty SeverityProperty =
        Property.Register<NotificationSeverity, SubstrateInfoBar>(
            defaultValue: NotificationSeverity.Information);

    /// <summary>Identifies the <see cref="CanClose"/> dependency property.</summary>
    public static readonly DependencyProperty CanCloseProperty =
        Property.Register<bool, SubstrateInfoBar>(
            defaultValue: true);

    /// <summary>Identifies the <see cref="IsOpen"/> dependency property.</summary>
    public static readonly DependencyProperty IsOpenProperty =
        Property.Register<bool, SubstrateInfoBar>(
            defaultValue: true);

    #endregion

    #region Properties

    /// <summary>Gets or sets the heading above the message.</summary>
    public string Title
    {
        get => Get<string>();
        set => Set(value);
    }

    /// <summary>Gets or sets the visual emphasis of the notification.</summary>
    public NotificationSeverity Severity
    {
        get => Get<NotificationSeverity>();
        set => Set(value);
    }

    /// <summary>Controls whether the user can dismiss the message.</summary>
    public bool CanClose
    {
        get => Get<bool>();
        set => Set(value);
    }

    /// <summary>Controls whether the message is displayed.</summary>
    public bool IsOpen
    {
        get => Get<bool>();
        set => Set(value);
    }

    #endregion

    #region Template

    /// <inheritdoc/>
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
