using Substrate.Core.Overlays;
using Substrate.DeveloperTools.ViewModels;
using Substrate.PresentationFramework.Controls;

namespace Substrate.DeveloperTools.Controls;

public partial class DeveloperConsole
    : SubstrateDockableControl, IDeveloperConsole
{
    public DeveloperConsole()
    {
        InitializeComponent();
    }

    public DeveloperConsole(DeveloperConsoleViewModel viewModel)
        : this()
    {
        DataContext = viewModel;
    }
}