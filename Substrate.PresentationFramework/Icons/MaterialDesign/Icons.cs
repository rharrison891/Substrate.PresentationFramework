using System.Windows.Markup;
using System.Windows.Media;

namespace Substrate.PresentationFramework.Icons;

/// <summary>Provides shared access to the bundled icon catalogs.</summary>
public static class IconFonts
{
    /// <summary>Gets the Material glyph catalog.</summary>
    public static MaterialIconFont Material { get; } = new();

    /// <summary>Gets the Segoe MDL2 Assets glyph catalog.</summary>
    public static Mdl2IconFont Mdl2 { get; } = new();
}

/// <summary>Creates glyph descriptors for a single font family.</summary>
public abstract class IconFont
{
    /// <summary>Gets the family used to render this catalog.</summary>
    public FontFamily FontFamily { get; }

    /// <summary>Associates the catalog with a font family.</summary>
    protected IconFont(FontFamily fontFamily)
    {
        FontFamily = fontFamily;
    }

    /// <summary>Pairs a Unicode code point with the catalog font.</summary>
    protected IconDescriptor Create(int codePoint)
        => new(codePoint, FontFamily);
}

/// <summary>Pairs a Unicode code point with the font used to render it.</summary>
/// <param name="CodePoint">Unicode scalar value, or zero for no glyph.</param>
/// <param name="FontFamily">Font used to display the glyph.</param>
public sealed record IconDescriptor(int CodePoint, FontFamily FontFamily)
{
    /// <summary>Gets the UTF-16 text for the code point, or an empty string for zero.</summary>
    public string Glyph => CodePoint == 0
        ? string.Empty
        : char.ConvertFromUtf32(CodePoint);
}

/// <summary>Resolves a named glyph to an icon descriptor in XAML.</summary>
[MarkupExtensionReturnType(typeof(IconDescriptor))]
public abstract class IconExtension<TIcon> : MarkupExtension
    where TIcon : struct, Enum
{
    /// <summary>Gets or sets the glyph selected in XAML.</summary>
    public TIcon Icon { get; set; }

    /// <summary>Gets the font catalog for the icon enumeration.</summary>
    protected abstract IconFont Provider { get; }

    /// <summary>Initializes the extension for property assignment.</summary>
    protected IconExtension() { }

    /// <summary>Initializes the extension with a named glyph.</summary>
    protected IconExtension(TIcon icon)
    {
        Icon = icon;
    }

    /// <summary>Returns a descriptor pairing the selected glyph with its catalog font.</summary>
    public override object ProvideValue(IServiceProvider serviceProvider)
    {
        return new IconDescriptor(
            Convert.ToInt32(Icon),
            Provider.FontFamily);
    }
}

/// <summary>Resolves a Segoe MDL2 Assets glyph in XAML.</summary>
public sealed class Mdl2Extension : IconExtension<Mdl2Icons>
{
    /// <summary>Initializes the extension for property assignment.</summary>
    public Mdl2Extension() { }

    /// <summary>Selects the supplied MDL2 glyph.</summary>
    public Mdl2Extension(Mdl2Icons icon) : base(icon) { }

    /// <inheritdoc/>
    protected override IconFont Provider => IconFonts.Mdl2;
}

/// <summary>Resolves a Material glyph in XAML.</summary>
public sealed class MaterialExtension : IconExtension<MaterialIcons>
{
    /// <summary>Initializes the extension for property assignment.</summary>
    public MaterialExtension() { }

    /// <summary>Selects the supplied Material glyph.</summary>
    public MaterialExtension(MaterialIcons icon) : base(icon) { }

    /// <inheritdoc/>
    protected override IconFont Provider => IconFonts.Material;
}
