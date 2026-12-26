using System.Windows;
using Substrate.PresentationFramework.Icons;
using Substrate.Logging;
using Substrate.DeveloperTools.Controls;

namespace Substrate.DeveloperTools.Providers;

/// <summary>Provides the log viewer for the developer console.</summary>
public sealed class LogTool(LogStore store) : IDeveloperToolProvider
{
    /// <inheritdoc/>
    public string Name => "Logs";

    /// <inheritdoc/>
    public string Description => "Live application logs";

    /// <inheritdoc/>
    public string Category => "Runtime";

    /// <inheritdoc/>
    public IconDescriptor Icon => IconFonts.Material.List;

    /// <inheritdoc/>
    public int Order => 0;

    /// <inheritdoc/>
    public FrameworkElement CreateView()
        => new LogView(store);
}
