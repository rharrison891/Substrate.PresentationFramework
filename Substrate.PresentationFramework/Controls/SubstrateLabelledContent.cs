using Substrate.PresentationFramework.Controls;
using Substrate.PresentationFramework.Properties;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Substrate.PresentationFramework.Controls;

/// <summary>
/// Presents arbitrary content alongside a configurable label.
/// </summary>
public class SubstrateLabelledContent : SubstrateContentControl
{
    static SubstrateLabelledContent()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(SubstrateLabelledContent),
            new FrameworkPropertyMetadata(typeof(SubstrateLabelledContent)));
    }

    #region Dependency Properties

    public static readonly DependencyProperty LabelProperty =
        Property.Register<object?, SubstrateLabelledContent>();

    public static readonly DependencyProperty LabelTemplateProperty =
        Property.Register<DataTemplate?, SubstrateLabelledContent>();

    public static readonly DependencyProperty LabelPlacementProperty =
        Property.Register<Dock, SubstrateLabelledContent>(Dock.Left);

    public static readonly DependencyProperty LabelWidthProperty =
        Property.Register<double, SubstrateLabelledContent>(double.NaN);

    public static readonly DependencyProperty LabelHeightProperty =
        Property.Register<double, SubstrateLabelledContent>(double.NaN);

    public static readonly DependencyProperty LabelSpacingProperty =
        Property.Register<double, SubstrateLabelledContent>(8d);

    public static readonly DependencyProperty LabelForegroundProperty =
        Property.Register<Brush?, SubstrateLabelledContent>();

    public static readonly DependencyProperty LabelBackgroundProperty =
        Property.Register<Brush?, SubstrateLabelledContent>();

    public static readonly DependencyProperty LabelFontSizeProperty =
        Property.Register<double, SubstrateLabelledContent>(12d);

    public static readonly DependencyProperty LabelFontWeightProperty =
        Property.Register<FontWeight, SubstrateLabelledContent>(
            FontWeights.Normal);

    public static readonly DependencyProperty LabelPaddingProperty =
        Property.Register<Thickness, SubstrateLabelledContent>(
            new Thickness(0));

    public static readonly DependencyProperty LabelHorizontalAlignmentProperty =
        Property.Register<HorizontalAlignment, SubstrateLabelledContent>(
            HorizontalAlignment.Left);

    public static readonly DependencyProperty LabelVerticalAlignmentProperty =
        Property.Register<VerticalAlignment, SubstrateLabelledContent>(
            VerticalAlignment.Center);

    public static readonly DependencyProperty LabelVisibilityProperty =
        Property.Register<Visibility, SubstrateLabelledContent>(
            Visibility.Visible);

    #endregion

    #region Label Properties

    public object? Label
    {
        get => Get<object?>();
        set => Set(value);
    }

    public DataTemplate? LabelTemplate
    {
        get => Get<DataTemplate?>();
        set => Set(value);
    }

    public Dock LabelPlacement
    {
        get => Get<Dock>();
        set => Set(value);
    }

    public double LabelWidth
    {
        get => Get<double>();
        set => Set(value);
    }

    public double LabelHeight
    {
        get => Get<double>();
        set => Set(value);
    }

    public double LabelSpacing
    {
        get => Get<double>();
        set => Set(value);
    }

    public Visibility LabelVisibility
    {
        get => Get<Visibility>();
        set => Set(value);
    }

    #endregion

    #region Appearance Properties

    public Brush? LabelForeground
    {
        get => Get<Brush?>();
        set => Set(value);
    }

    public Brush? LabelBackground
    {
        get => Get<Brush?>();
        set => Set(value);
    }

    public double LabelFontSize
    {
        get => Get<double>();
        set => Set(value);
    }

    public FontWeight LabelFontWeight
    {
        get => Get<FontWeight>();
        set => Set(value);
    }

    public Thickness LabelPadding
    {
        get => Get<Thickness>();
        set => Set(value);
    }

    #endregion

    #region Alignment Properties

    public HorizontalAlignment LabelHorizontalAlignment
    {
        get => Get<HorizontalAlignment>();
        set => Set(value);
    }

    public VerticalAlignment LabelVerticalAlignment
    {
        get => Get<VerticalAlignment>();
        set => Set(value);
    }

    #endregion
}