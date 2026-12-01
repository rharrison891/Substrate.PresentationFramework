using Substrate.PresentationFramework.Icons;
using Substrate.PresentationFramework.Properties;
using System.Windows;

namespace Substrate.PresentationFramework.Controls;

public class IconBlock : SubstrateControl
{
    static IconBlock()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(IconBlock),
            new FrameworkPropertyMetadata(typeof(IconBlock)));
    }

    public static readonly DependencyProperty IconProperty =
        Property.Register<IconDescriptor, IconBlock>(
            IconFonts.Mdl2.Info);

    public IconDescriptor? Icon
    {
        get => Get<IconDescriptor>();
        set => Set(value);
    }
}
public class IconButton : SubstrateButton
{
    static IconButton()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(IconButton),
            new FrameworkPropertyMetadata(typeof(IconButton)));
    }

    public static readonly DependencyProperty IconProperty =
        Property.Register<IconDescriptor, IconButton>(
            IconFonts.Mdl2.Info);

    public IconDescriptor? Icon
    {
        get => Get<IconDescriptor>();
        set => Set(value);
    }
}
