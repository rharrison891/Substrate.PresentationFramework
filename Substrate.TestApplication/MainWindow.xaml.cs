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
        ChangedCommand = new DemoCommand(p => Status = "TextChanged received: " + p?.GetType().Name);
        ClickedCommand = new DemoCommand(p => Status = "Click received: " + p?.GetType().Name);
        Name = "Edit this text";
    }
}
internal sealed class DemoCommand(Action<object?> execute) : ICommand
{
    public bool CanExecute(object? parameter) => true;
    public void Execute(object? parameter) => execute(parameter);
    public event EventHandler? CanExecuteChanged { add { } remove { } }
}
