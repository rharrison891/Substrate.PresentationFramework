using Substrate.DeveloperTools.ViewModels;
using Substrate.Logging;
using System.Windows;
using System.Windows.Controls;

namespace Substrate.DeveloperTools.Controls;

/// <remarks>Displays log history and severity filters.</remarks>
public partial class LogView : UserControl
{
    private readonly LogStore _store;
    private int _refreshPending;

    /// <summary>Gets the log filtering and display model.</summary>
    public LogViewModel ViewModel { get; }

    /// <summary>Initializes the log viewer.</summary>
    public LogView(LogStore store)
    {
        _store = store;
        ViewModel = new(store);

        InitializeComponent();

        DataContext = ViewModel;

        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        _store.EntryPublished += OnEntryPublished;
        ViewModel.Refresh();
    }

    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        _store.EntryPublished -= OnEntryPublished;
    }

    private void OnEntryPublished(LogEntry entry)
    {
        if (Interlocked.Exchange(ref _refreshPending, 1) == 1)
            return;

        Dispatcher.InvokeAsync(() =>
        {
            Interlocked.Exchange(ref _refreshPending, 0);
            if (IsLoaded)
                ViewModel.Refresh();
        });
    }
}
