using System.Windows;
using Substrate.DeveloperTools.Controls;
using Substrate.PresentationFramework.Icons;

namespace Substrate.DeveloperTools.Providers;

internal sealed class BindingTool : IDeveloperToolProvider
{
    public string Name => "Binding Explorer";
    public string Description => "Inspect live WPF bindings";
    public string Category => "Runtime";
    public IconDescriptor Icon => IconFonts.Material.Search;
    public int Order => 10;
    public FrameworkElement CreateView() => new BindingView();
}
