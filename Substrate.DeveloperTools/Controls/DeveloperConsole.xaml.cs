using Substrate.Core.Overlays;
using Substrate.DeveloperTools.ViewModels;
using Substrate.PresentationFramework.Controls;

namespace Substrate.DeveloperTools.Controls;

/// <remarks>Hosts the developer tool browser.</remarks>
public partial class DeveloperConsole
    : SubstrateDockableControl, IDeveloperConsole
{
    /// <summary>Initializes the developer console layout.</summary>
    public DeveloperConsole()
    {
        InitializeComponent();
    }

    /// <summary>Initializes the console with the supplied tool browser.</summary>
    public DeveloperConsole(DeveloperConsoleViewModel viewModel)
        : this()
    {
        DataContext = viewModel;
    }
}
