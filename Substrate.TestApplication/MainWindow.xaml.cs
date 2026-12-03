using System.Windows.Input;
using Substrate.Core;
using Substrate.PresentationFramework.Controls;

namespace Substrate.TestApplication;

public partial class MainWindow : SubstrateWindow
{
    public MainWindow() { InitializeComponent(); DataContext = new DemoViewModel(); }
}
public sealed class DemoViewModel : SubstrateObject
{
    public string? Name { get => Get<string?>(); set => Set(value); }
    public string? Status { get => Get<string?>(); set => Set(value); }
    public ICommand ChangedCommand { get; }
    public ICommand ClickedCommand { get; }
    public DemoViewModel()
    {
        ChangedCommand = new SubstrateCommand(p => Status = "TextChanged received: " + p?.GetType().Name);
        ClickedCommand = new SubstrateCommand(p => Status = "Click received: " + p?.GetType().Name);
        Name = "Edit this text";
    }
}
