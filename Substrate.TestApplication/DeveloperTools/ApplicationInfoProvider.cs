using System.Windows;
using System.Windows.Controls;
using Substrate.DeveloperTools.Providers;
using Substrate.PresentationFramework.Icons;

namespace Substrate.TestApplication.DeveloperTools;

/// <summary>Displays sample application details in the developer console.</summary>
public class ApplicationInfoProvider : DeveloperToolProvider
{
    /// <inheritdoc/>
    public override string Name => "Application";

    /// <inheritdoc/>
    public override string Description =>
        "General information about the running application.";

    /// <inheritdoc/>
    public override string Category => "Runtime";

    /// <inheritdoc/>
    public override IconDescriptor Icon => IconFonts.Material.Computer;

    /// <inheritdoc/>
    public override int Order => 0;

    /// <inheritdoc/>
    public override FrameworkElement CreateView()
    {
        var panel = new StackPanel();

        panel.Children.Add(CreateEntry(
            "Application",
            AppDomain.CurrentDomain.FriendlyName));

        panel.Children.Add(CreateEntry(
            "Runtime",
            Environment.Version.ToString()));

        panel.Children.Add(CreateEntry(
            "Operating System",
            Environment.OSVersion.ToString()));

        panel.Children.Add(CreateEntry(
            "Logical Processors",
            Environment.ProcessorCount.ToString()));

        panel.Children.Add(CreateEntry(
            "Managed Memory",
            $"{GC.GetTotalMemory(false) / 1048576d:N2} MB"));

        return panel;
    }

    private static FrameworkElement CreateEntry(
        string name,
        string value)
    {
        var panel = new StackPanel
        {
            Margin = new Thickness(0, 0, 0, 16)
        };

        panel.Children.Add(new TextBlock
        {
            Text = name,
            FontWeight = FontWeights.SemiBold,
            Opacity = 0.7
        });

        panel.Children.Add(new TextBlock
        {
            Text = value,
            FontSize = 16
        });

        return panel;
    }
}
