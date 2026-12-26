using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Substrate.Core;
using Substrate.DeveloperTools.Models;

namespace Substrate.DeveloperTools.Controls;

internal partial class BindingView : UserControl
{
    private const string All = "All instances";
    private readonly BindingInspection inspection = new();
    private readonly ObservableCollection<BindingRow> displayed = [];

    public SubstrateCommand<string> CopyDetailsCommand { get; }
    private readonly DispatcherTimer timer = new(DispatcherPriority.Background)
    {
        Interval = TimeSpan.FromSeconds(1)
    };
    private List<BindingRow> rows = [];

    internal bool Sampling => timer.IsEnabled;

    public BindingView()
    {
        CopyDetailsCommand = new(OnCopyDetails);

        InitializeComponent();
        Results.ItemsSource = displayed;
        Instances.SelectionChanged += (_, _) => Filter();
        Query.TextChanged += (_, _) => Filter();
        Errors.Click += (_, _) => Filter();
        timer.Tick += (_, _) => Sample();
        Loaded += (_, _) => UpdateActivity();
        Unloaded += (_, _) => Stop();
        IsVisibleChanged += (_, _) => UpdateActivity();

    }

    private void OnCopyDetails(string? parameter)
    {
        Clipboard.SetText(parameter ?? "");
    }

    private void UpdateActivity()
    {
        if (!IsLoaded || !IsVisible)
            Stop();
        else if (!timer.IsEnabled)
        {
            Refresh();
            timer.Start();
        }
    }

    private void Stop()
    {
        timer.Stop();
        inspection.Clear();
        rows.Clear();
        displayed.Clear();
        Instances.ItemsSource = null;
    }

    private void RefreshClick(object sender, RoutedEventArgs e) => Refresh();

    private void Refresh()
    {
        inspection.Clear();
        if (Application.Current is { } app && app.CheckAccess())
        {
            foreach (Window window in app.Windows)
                if (window.CheckAccess() && window.IsVisible)
                    inspection.Discover(window);
        }
        else if (Window.GetWindow(this) is { } host)
            inspection.Discover(host);
        Sample();
    }

    private void Sample()
    {
        var snapshot = inspection.Read();
        if (Instances.ItemsSource != null && rows.SequenceEqual(snapshot))
            return;
        rows = snapshot;
        var choices = rows.SelectMany(r => new[] { r.View, r.Context, r.Source })
            .Where(s => s != "Unavailable").Distinct().Order().Prepend(All).ToArray();
        if (Instances.ItemsSource is not string[] previous || !previous.SequenceEqual(choices))
        {
            var selected = Instances.SelectedItem as string;
            Instances.ItemsSource = choices;
            Instances.SelectedItem = selected != null && choices.Contains(selected) ? selected : All;
        }
        Filter();
    }

    private void Filter()
    {
        if (Instances.SelectedItem is not string instance)
            return;
        var selected = (Results.SelectedItem as BindingRow)?.Key;
        int i = 0;
        foreach (var row in rows)
        {
            if (instance != All && row.Context != instance && row.Source != instance && row.View != instance ||
                Errors.IsChecked == true && !row.Problem ||
                !row.Details.Contains(Query.Text, StringComparison.OrdinalIgnoreCase))
                continue;
            if (i == displayed.Count)
                displayed.Add(row);
            else if (displayed[i] != row)
                displayed[i] = row;
            i++;
        }
        while (displayed.Count > i)
            displayed.RemoveAt(displayed.Count - 1);
        Results.SelectedItem = displayed.FirstOrDefault(r => r.Key == selected) ?? displayed.FirstOrDefault();
    }
}
