using Substrate.DeveloperTools.Providers;
using Substrate.PresentationFramework.Icons;
using System.Windows;

public abstract class DeveloperToolProvider : IDeveloperToolProvider
{
    public abstract string Name { get; }

    public virtual string Description => string.Empty;

    public virtual string Category => "General";

    public virtual IconDescriptor Icon =>
        new((int)Mdl2Icons.Info, IconFonts.Mdl2.FontFamily);

    public virtual int Order => 0;

    public abstract FrameworkElement CreateView();
}