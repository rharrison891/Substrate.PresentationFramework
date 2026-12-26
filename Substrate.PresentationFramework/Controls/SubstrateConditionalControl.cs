using Substrate.PresentationFramework.Properties;
using System.Windows;

namespace Substrate.PresentationFramework.Controls;

public class SubstrateConditionalControl : SubstrateControl
{
    static SubstrateConditionalControl()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(SubstrateConditionalControl),
            new FrameworkPropertyMetadata(typeof(SubstrateConditionalControl)));
    }

    public static readonly DependencyProperty PredicateProperty = Property.Register<bool?, SubstrateConditionalControl>(null);
    
    public static readonly DependencyProperty NullContentProperty = Property.Register<object, SubstrateConditionalControl>(null);
    public static readonly DependencyProperty TrueContentProperty = Property.Register<object, SubstrateConditionalControl>(null);
    public static readonly DependencyProperty FalseContentProperty = Property.Register<object, SubstrateConditionalControl>(null);
    
    public static readonly DependencyProperty NullContentTemplateProperty = Property.Register<DataTemplate, SubstrateConditionalControl>(null);
    public static readonly DependencyProperty TrueContentTemplateProperty = Property.Register<DataTemplate, SubstrateConditionalControl>(null);
    public static readonly DependencyProperty FalseContentTemplateProperty = Property.Register<DataTemplate, SubstrateConditionalControl>(null);

    public bool? Predicate { get => Get<bool?>(); set => Set(value); }

    public object? NullContent { get => Get<object?>(); set => Set(value); }
    public object? TrueContent { get => Get<object?>(); set => Set(value); }
    public object? FalseContent { get => Get<object?>(); set => Set(value); }

    public DataTemplate? NullContentTemplate { get => Get<DataTemplate?>(); set => Set(value); }
    public DataTemplate? TrueContentTemplate { get => Get<DataTemplate?>(); set => Set(value); }
    public DataTemplate? FalseContentTemplate { get => Get<DataTemplate?>(); set => Set(value); }
}
