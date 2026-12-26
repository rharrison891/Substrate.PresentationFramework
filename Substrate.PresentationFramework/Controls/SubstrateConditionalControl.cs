using Substrate.PresentationFramework.Properties;
using System.Windows;

namespace Substrate.PresentationFramework.Controls;

/// <summary>Selects content and a template using a nullable Boolean value.</summary>
public class SubstrateConditionalControl : SubstrateControl
{
    static SubstrateConditionalControl()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(SubstrateConditionalControl),
            new FrameworkPropertyMetadata(typeof(SubstrateConditionalControl)));
    }

    /// <summary>Identifies the <see cref="Predicate"/> dependency property.</summary>
    public static readonly DependencyProperty PredicateProperty = Property.Register<bool?, SubstrateConditionalControl>(null);

    /// <summary>Identifies the <see cref="NullContent"/> dependency property.</summary>
    public static readonly DependencyProperty NullContentProperty = Property.Register<object, SubstrateConditionalControl>(null);

    /// <summary>Identifies the <see cref="TrueContent"/> dependency property.</summary>
    public static readonly DependencyProperty TrueContentProperty = Property.Register<object, SubstrateConditionalControl>(null);

    /// <summary>Identifies the <see cref="FalseContent"/> dependency property.</summary>
    public static readonly DependencyProperty FalseContentProperty = Property.Register<object, SubstrateConditionalControl>(null);

    /// <summary>Identifies the <see cref="NullContentTemplate"/> dependency property.</summary>
    public static readonly DependencyProperty NullContentTemplateProperty = Property.Register<DataTemplate, SubstrateConditionalControl>(null);

    /// <summary>Identifies the <see cref="TrueContentTemplate"/> dependency property.</summary>
    public static readonly DependencyProperty TrueContentTemplateProperty = Property.Register<DataTemplate, SubstrateConditionalControl>(null);

    /// <summary>Identifies the <see cref="FalseContentTemplate"/> dependency property.</summary>
    public static readonly DependencyProperty FalseContentTemplateProperty = Property.Register<DataTemplate, SubstrateConditionalControl>(null);

    /// <summary>Gets or sets the value that selects the active branch.</summary>
    public bool? Predicate { get => Get<bool?>(); set => Set(value); }

    /// <summary>Gets or sets the content used when the predicate is null.</summary>
    public object? NullContent { get => Get<object?>(); set => Set(value); }

    /// <summary>Gets or sets the content used when the predicate is true.</summary>
    public object? TrueContent { get => Get<object?>(); set => Set(value); }

    /// <summary>Gets or sets the content used when the predicate is false.</summary>
    public object? FalseContent { get => Get<object?>(); set => Set(value); }

    /// <summary>Gets or sets the template used when the predicate is null.</summary>
    public DataTemplate? NullContentTemplate { get => Get<DataTemplate?>(); set => Set(value); }

    /// <summary>Gets or sets the template used when the predicate is true.</summary>
    public DataTemplate? TrueContentTemplate { get => Get<DataTemplate?>(); set => Set(value); }

    /// <summary>Gets or sets the template used when the predicate is false.</summary>
    public DataTemplate? FalseContentTemplate { get => Get<DataTemplate?>(); set => Set(value); }
}
