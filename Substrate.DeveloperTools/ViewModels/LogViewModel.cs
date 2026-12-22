using Microsoft.Extensions.Logging;
using Substrate.Core;
using Substrate.Logging;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;

namespace Substrate.DeveloperTools.ViewModels;

public sealed class LogViewModel : SubstrateObject
{
    private readonly LogStore _store;

    public SubstrateCommand ClearCommand { get; }

    public ICollectionView FilteredLogs { get; }

    public ObservableCollection<LogEntry> LogEntries { get; } = new();

    public LogViewModel(LogStore store)
    {
        _store = store;
        ShowTrace = ShowDebug = ShowInformation = ShowWarning = ShowError = ShowCritical = true;

        FilteredLogs = new ListCollectionView(LogEntries)
        {
            Filter = item =>
                item is LogEntry entry && (entry.Level switch
                {
                    LogLevel.Trace => ShowTrace,
                    LogLevel.Debug => ShowDebug,
                    LogLevel.Information => ShowInformation,
                    LogLevel.Warning => ShowWarning,
                    LogLevel.Error => ShowError,
                    LogLevel.Critical => ShowCritical,
                    _ => false
                })
        };

        ClearCommand = new SubstrateCommand(OnClear);

        FilteredLogs.SortDescriptions.Add(
            new SortDescription(
                nameof(LogEntry.Timestamp),
                ListSortDirection.Descending));

    }

    public bool ShowTrace
    {
        get => Get<bool>();
        set => SetFilter(value);
    }

    public bool ShowDebug
    {
        get => Get<bool>();
        set => SetFilter(value);
    }

    public bool ShowInformation
    {
        get => Get<bool>();
        set => SetFilter(value);
    }

    public bool ShowWarning
    {
        get => Get<bool>();
        set => SetFilter(value);
    }

    public bool ShowError
    {
        get => Get<bool>();
        set => SetFilter(value);
    }

    public bool ShowCritical
    {
        get => Get<bool>();
        set => SetFilter(value);
    }

    private void SetFilter(bool value, [System.Runtime.CompilerServices.CallerMemberName] string name = "")
    {
        if (Set(value, name))
            FilteredLogs?.Refresh();
    }

    public void Refresh()
    {
        var entries = _store.LogEntries;
        var count = LogEntries.Count;

        // Detect a cleared or replaced log history.
        if (count > entries.Count ||
            (count > 0 &&
             !ReferenceEquals(LogEntries[count - 1], entries[count - 1])))
        {
            LogEntries.Clear();
        }

        // Append only new entries.
        for (int i = LogEntries.Count; i < entries.Count; i++)
        {
            LogEntries.Add(entries[i]);
        }
    }

    private void OnClear()
    {
        _store.Clear();
        LogEntries.Clear();
    }
}