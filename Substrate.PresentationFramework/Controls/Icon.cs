using Substrate.PresentationFramework.Icons;
using Substrate.PresentationFramework.Properties;
using System.Windows;

namespace Substrate.PresentationFramework.Controls;

/// <summary>Displays a glyph using the font specified by its descriptor.</summary>
public class IconBlock : SubstrateControl
{
    static IconBlock()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(IconBlock),
            new FrameworkPropertyMetadata(typeof(IconBlock)));
    }

    /// <summary>Identifies the <see cref="Icon"/> dependency property.</summary>
    public static readonly DependencyProperty IconProperty =
        Property.Register<IconDescriptor, IconBlock>(
            IconFonts.Mdl2.Info);

    /// <summary>Gets or sets the glyph and font to display.</summary>
    public IconDescriptor? Icon
    {
        get => Get<IconDescriptor>();
        set => Set(value);
    }
}

/// <summary>Displays an actionable icon.</summary>
public class IconButton : SubstrateButton
{
    static IconButton()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(IconButton),
            new FrameworkPropertyMetadata(typeof(IconButton)));
    }

    /// <summary>Identifies the <see cref="Icon"/> dependency property.</summary>
    public static readonly DependencyProperty IconProperty =
        Property.Register<IconDescriptor, IconButton>(
            IconFonts.Mdl2.Info);

    /// <summary>Gets or sets the glyph and font for the button.</summary>
    public IconDescriptor? Icon
    {
        get => Get<IconDescriptor>();
        set => Set(value);
    }
}
