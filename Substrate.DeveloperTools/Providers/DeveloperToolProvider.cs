using Substrate.DeveloperTools.Providers;
using Substrate.PresentationFramework.Icons;
using System.Windows;

/// <summary>Supplies default metadata for tools that implement a name and view factory.</summary>
public abstract class DeveloperToolProvider : IDeveloperToolProvider
{
    /// <inheritdoc/>
    public abstract string Name { get; }

    /// <inheritdoc/>
    public virtual string Description => string.Empty;

    /// <inheritdoc/>
    public virtual string Category => "General";

    /// <inheritdoc/>
    public virtual IconDescriptor Icon =>
        new((int)Mdl2Icons.Info, IconFonts.Mdl2.FontFamily);

    /// <inheritdoc/>
    public virtual int Order => 0;

    /// <inheritdoc/>
    public abstract FrameworkElement CreateView();
}
