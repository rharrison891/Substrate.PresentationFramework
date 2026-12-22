using System.Windows;
using Substrate.PresentationFramework.Icons;
using Substrate.Logging;
using Substrate.DeveloperTools.Controls;

namespace Substrate.DeveloperTools.Providers;

public sealed class LogTool(LogStore store) : IDeveloperToolProvider
{
    public string Name => "Logs";

    public string Description => "Live application logs";

    public string Category => "Runtime";

    public IconDescriptor Icon => IconFonts.Material.List;

    public int Order => 0;

    public FrameworkElement CreateView()
        => new LogView(store);
}