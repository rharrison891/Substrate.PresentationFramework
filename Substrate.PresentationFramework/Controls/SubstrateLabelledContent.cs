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

    /// <summary>Identifies the <see cref="Label"/> dependency property.</summary>
    public static readonly DependencyProperty LabelProperty =
        Property.Register<object?, SubstrateLabelledContent>();

    /// <summary>Identifies the <see cref="LabelTemplate"/> dependency property.</summary>
    public static readonly DependencyProperty LabelTemplateProperty =
        Property.Register<DataTemplate?, SubstrateLabelledContent>();

    /// <summary>Identifies the <see cref="LabelPlacement"/> dependency property.</summary>
    public static readonly DependencyProperty LabelPlacementProperty =
        Property.Register<Dock, SubstrateLabelledContent>(Dock.Left);

    /// <summary>Identifies the <see cref="LabelWidth"/> dependency property.</summary>
    public static readonly DependencyProperty LabelWidthProperty =
        Property.Register<double, SubstrateLabelledContent>(double.NaN);

    /// <summary>Identifies the <see cref="LabelHeight"/> dependency property.</summary>
    public static readonly DependencyProperty LabelHeightProperty =
        Property.Register<double, SubstrateLabelledContent>(double.NaN);

    /// <summary>Identifies the <see cref="LabelSpacing"/> dependency property.</summary>
    public static readonly DependencyProperty LabelSpacingProperty =
        Property.Register<double, SubstrateLabelledContent>(8d);

    /// <summary>Identifies the <see cref="LabelForeground"/> dependency property.</summary>
    public static readonly DependencyProperty LabelForegroundProperty =
        Property.Register<Brush?, SubstrateLabelledContent>();

    /// <summary>Identifies the <see cref="LabelBackground"/> dependency property.</summary>
    public static readonly DependencyProperty LabelBackgroundProperty =
        Property.Register<Brush?, SubstrateLabelledContent>();

    /// <summary>Identifies the <see cref="LabelFontSize"/> dependency property.</summary>
    public static readonly DependencyProperty LabelFontSizeProperty =
        Property.Register<double, SubstrateLabelledContent>(12d);

    /// <summary>Identifies the <see cref="LabelFontWeight"/> dependency property.</summary>
    public static readonly DependencyProperty LabelFontWeightProperty =
        Property.Register<FontWeight, SubstrateLabelledContent>(
            FontWeights.Normal);

    /// <summary>Identifies the <see cref="LabelPadding"/> dependency property.</summary>
    public static readonly DependencyProperty LabelPaddingProperty =
        Property.Register<Thickness, SubstrateLabelledContent>(
            new Thickness(0));

    /// <summary>Identifies the <see cref="LabelHorizontalAlignment"/> dependency property.</summary>
    public static readonly DependencyProperty LabelHorizontalAlignmentProperty =
        Property.Register<HorizontalAlignment, SubstrateLabelledContent>(
            HorizontalAlignment.Left);

    /// <summary>Identifies the <see cref="LabelVerticalAlignment"/> dependency property.</summary>
    public static readonly DependencyProperty LabelVerticalAlignmentProperty =
        Property.Register<VerticalAlignment, SubstrateLabelledContent>(
            VerticalAlignment.Center);

    /// <summary>Identifies the <see cref="LabelVisibility"/> dependency property.</summary>
    public static readonly DependencyProperty LabelVisibilityProperty =
        Property.Register<Visibility, SubstrateLabelledContent>(
            Visibility.Visible);

    #endregion

    #region Label Properties

    /// <summary>Gets or sets the content displayed alongside the main content.</summary>
    public object? Label
    {
        get => Get<object?>();
        set => Set(value);
    }

    /// <summary>Gets or sets the template used to present the label.</summary>
    public DataTemplate? LabelTemplate
    {
        get => Get<DataTemplate?>();
        set => Set(value);
    }

    /// <summary>Positions the label relative to the main content.</summary>
    public Dock LabelPlacement
    {
        get => Get<Dock>();
        set => Set(value);
    }

    /// <summary>Gets or sets the label width.</summary>
    public double LabelWidth
    {
        get => Get<double>();
        set => Set(value);
    }

    /// <summary>Gets or sets the label height.</summary>
    public double LabelHeight
    {
        get => Get<double>();
        set => Set(value);
    }

    /// <summary>Gets or sets the gap between label and content.</summary>
    public double LabelSpacing
    {
        get => Get<double>();
        set => Set(value);
    }

    /// <summary>Gets or sets the visibility of the label.</summary>
    public Visibility LabelVisibility
    {
        get => Get<Visibility>();
        set => Set(value);
    }

    #endregion

    #region Appearance Properties

    /// <summary>Gets or sets the label text brush.</summary>
    public Brush? LabelForeground
    {
        get => Get<Brush?>();
        set => Set(value);
    }

    /// <summary>Gets or sets the label background brush.</summary>
    public Brush? LabelBackground
    {
        get => Get<Brush?>();
        set => Set(value);
    }

    /// <summary>Gets or sets the label font size.</summary>
    public double LabelFontSize
    {
        get => Get<double>();
        set => Set(value);
    }

    /// <summary>Gets or sets the label font weight.</summary>
    public FontWeight LabelFontWeight
    {
        get => Get<FontWeight>();
        set => Set(value);
    }

    /// <summary>Gets or sets the padding inside the label.</summary>
    public Thickness LabelPadding
    {
        get => Get<Thickness>();
        set => Set(value);
    }

    #endregion

    #region Alignment Properties

    /// <summary>Gets or sets the horizontal alignment of the label.</summary>
    public HorizontalAlignment LabelHorizontalAlignment
    {
        get => Get<HorizontalAlignment>();
        set => Set(value);
    }

    /// <summary>Gets or sets the vertical alignment of the label.</summary>
    public VerticalAlignment LabelVerticalAlignment
    {
        get => Get<VerticalAlignment>();
        set => Set(value);
    }

    #endregion
}
