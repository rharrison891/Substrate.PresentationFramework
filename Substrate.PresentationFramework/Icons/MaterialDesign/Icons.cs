using Substrate.PresentationFramework.Icons;
using System.Windows.Markup;
using System.Windows.Media;

namespace Substrate.PresentationFramework.Icons;
public static class IconFonts
{
    public static MaterialIconFont Material { get; } = new();
    public static Mdl2IconFont Mdl2 { get; } = new();
}

public abstract class IconFont
{
    public FontFamily FontFamily { get; }

    protected IconFont(FontFamily fontFamily)
    {
        FontFamily = fontFamily;
    }

    protected IconDescriptor Create(int codePoint)
        => new(codePoint, FontFamily);
}


public sealed record IconDescriptor(int CodePoint, FontFamily FontFamily)
{
    public string Glyph => CodePoint == 0
        ? string.Empty
        : char.ConvertFromUtf32(CodePoint);
}

[MarkupExtensionReturnType(typeof(IconDescriptor))]
public abstract class IconExtension<TIcon> : MarkupExtension
    where TIcon : struct, Enum
{
    public TIcon Icon { get; set; }

    protected abstract IconFont Provider { get; }

    protected IconExtension() { }

    protected IconExtension(TIcon icon)
    {
        Icon = icon;
    }

    public override object ProvideValue(IServiceProvider serviceProvider)
    {
        return new IconDescriptor(
            Convert.ToInt32(Icon),
            Provider.FontFamily);
    }
}

public sealed class Mdl2Extension : IconExtension<Mdl2Icons>
{
    public Mdl2Extension() { }

    public Mdl2Extension(Mdl2Icons icon) : base(icon) { }

    protected override IconFont Provider => IconFonts.Mdl2;
}

public sealed class MaterialExtension : IconExtension<MaterialIcons>
{
    public MaterialExtension() { }

    public MaterialExtension(MaterialIcons icon) : base(icon) { }

    protected override IconFont Provider => IconFonts.Material;
}

