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

    public static readonly DependencyProperty PredicateProperty = 
        DependencyProperty.Register(nameof(Predicate), typeof(bool?), typeof(SubstrateConditionalControl), 
            new FrameworkPropertyMetadata(null));
    public static readonly DependencyProperty NullContentProperty =
        DependencyProperty.Register(nameof(NullContent), typeof(object), typeof(SubstrateConditionalControl),
            new FrameworkPropertyMetadata(null));
    public static readonly DependencyProperty TrueContentProperty =
        DependencyProperty.Register(nameof(TrueContent), typeof(object), typeof(SubstrateConditionalControl),
            new FrameworkPropertyMetadata(null));
    public static readonly DependencyProperty FalseContentProperty =
        DependencyProperty.Register(nameof(FalseContent), typeof(object), typeof(SubstrateConditionalControl),
            new FrameworkPropertyMetadata(null));
    public static readonly DependencyProperty NullContentTemplateProperty =
        DependencyProperty.Register(nameof(NullContentTemplate), typeof(DataTemplate), typeof(SubstrateConditionalControl),
            new FrameworkPropertyMetadata(null));
    public static readonly DependencyProperty TrueContentTemplateProperty =
        DependencyProperty.Register(nameof(TrueContentTemplate), typeof(DataTemplate), typeof(SubstrateConditionalControl),
            new FrameworkPropertyMetadata(null));
    public static readonly DependencyProperty FalseContentTemplateProperty =
        DependencyProperty.Register(nameof(FalseContentTemplate), typeof(DataTemplate), typeof(SubstrateConditionalControl),
            new FrameworkPropertyMetadata(null));

    public bool? Predicate { get => Get<bool>(); set => Set(value); }
    public Object? NullContent { get => Get<object>(); set => Set(value); }
    public Object? TrueContent { get => Get<object>(); set => Set(value); }
    public Object? FalseContent { get => Get<object>(); set => Set(value); }
    public DataTemplate? NullContentTemplate { get => Get<DataTemplate>(); set => Set(value); }
    public DataTemplate? TrueContentTemplate { get => Get<DataTemplate>(); set => Set(value); }
    public DataTemplate? FalseContentTemplate { get => Get<DataTemplate>(); set => Set(value); }
}
