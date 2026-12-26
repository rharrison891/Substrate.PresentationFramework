using Microsoft.Extensions.Logging;
using Substrate.Core;
using Substrate.Logging;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;

namespace Substrate.DeveloperTools.ViewModels;

/// <summary>Maintains the log viewer and its severity filters.</summary>
public sealed class LogViewModel : SubstrateObject
{
    private readonly LogStore _store;

    /// <summary>Gets the command that clears log history.</summary>
    public SubstrateCommand ClearCommand { get; }

    /// <summary>Gets the view after filtering by severity.</summary>
    public ICollectionView FilteredLogs { get; }

    /// <summary>Gets the entries displayed by the viewer before filtering.</summary>
    public ObservableCollection<LogEntry> LogEntries { get; } = new();

    /// <summary>Initializes the viewer from the shared log store.</summary>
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

    /// <summary>Controls whether trace entries are visible.</summary>
    public bool ShowTrace
    {
        get => Get<bool>();
        set => SetFilter(value);
    }

    /// <summary>Controls whether debug entries are visible.</summary>
    public bool ShowDebug
    {
        get => Get<bool>();
        set => SetFilter(value);
    }

    /// <summary>Controls whether informational entries are visible.</summary>
    public bool ShowInformation
    {
        get => Get<bool>();
        set => SetFilter(value);
    }

    /// <summary>Controls whether warning entries are visible.</summary>
    public bool ShowWarning
    {
        get => Get<bool>();
        set => SetFilter(value);
    }

    /// <summary>Controls whether error entries are visible.</summary>
    public bool ShowError
    {
        get => Get<bool>();
        set => SetFilter(value);
    }

    /// <summary>Controls whether critical entries are visible.</summary>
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

    /// <summary>Appends new entries and rebuilds the displayed history if the store was cleared or replaced.</summary>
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
