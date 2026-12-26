using System.Windows.Input;
using Substrate.Core;
using Substrate.PresentationFramework.Controls;

namespace Substrate.TestApplication;

/// <remarks>Demonstrates generated event commands.</remarks>
public partial class MainWindow : SubstrateWindow
{
    /// <summary>Initializes the event command demonstration.</summary>
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new DemoViewModel();
    }
}

/// <summary>Displays the arguments received from generated event commands.</summary>
public sealed class DemoViewModel : SubstrateObject
{
    /// <summary>Gets or sets the sample text.</summary>
    public string? Name { get => Get<string?>(); set => Set(value); }

    /// <summary>Gets or sets the latest event report.</summary>
    public string? Status { get => Get<string?>(); set => Set(value); }

    /// <summary>Reports text change events.</summary>
    public ICommand ChangedCommand { get; }

    /// <summary>Reports button clicks.</summary>
    public ICommand ClickedCommand { get; }

    /// <summary>Creates the sample commands and initial text.</summary>
    public DemoViewModel()
    {
        ChangedCommand = new SubstrateCommand(p => Status = "TextChanged received: " + p?.GetType().Name);
        ClickedCommand = new SubstrateCommand(p => Status = "Click received: " + p?.GetType().Name);
        Name = "Edit this text";
    }
}
