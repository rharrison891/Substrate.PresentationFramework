using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Markup;
using System.Windows.Threading;
using Microsoft.Extensions.DependencyInjection;
using Substrate.Core;
using Substrate.DeveloperTools.Controls;
using Substrate.DeveloperTools.DependencyInjection;
using Substrate.DeveloperTools.Models;
using Substrate.DeveloperTools.Providers;
using Substrate.PresentationFramework.Controls;

namespace Substrate.WpfTests;

internal static partial class Program
{
    private sealed class Basket : SubstrateObject
    {
        public ObservableCollection<string> Items { get; } = [];
        public static readonly ComputedProperty HasItemsProperty =
            ObservableProperty.RegisterComputed<Basket>([nameof(Items)]);
        public bool HasItems => Items.Count > 0;
    }

    private static void VerifyCollectionPredicate()
    {
        var basket = new Basket();
        var choice = new SubstrateConditionalControl
        {
            DataContext = basket,
            TrueContent = new TextBlock { Text = "Ready" },
            FalseContent = new TextBlock { Text = "Empty" }
        };
        choice.SetBinding(SubstrateConditionalControl.PredicateProperty, new Binding(nameof(Basket.HasItems)));
        InitializeDetached(choice);
        Check("Empty");
        basket.Items.Add("item");
        Check("Ready");
        basket.Items.RemoveAt(0);
        Check("Empty");

        void Check(string expected)
        {
            RunDispatcherThrough(DispatcherPriority.ApplicationIdle);
            Layout(choice, new Size(200, 60));
            var presenter = (ContentPresenter)choice.Template.FindName("Presenter", choice);
            Assert(System.Windows.Media.VisualTreeHelper.GetChild(presenter, 0) is TextBlock text && text.Text == expected,
                $"Expected conditional content '{expected}'.");
        }
    }

    private sealed class ItemModel : INotifyPropertyChanged
    {
        public string Title { get; set; } = "first";
        public int Reads { get; private set; }
        public string Computed { get { Reads++; return Title; } }
        public event PropertyChangedEventHandler? PropertyChanged;
        public void Notify() => PropertyChanged?.Invoke(this, new(nameof(Title)));
    }

    private static void VerifyBindingRegistration()
    {
        var services = new ServiceCollection().AddSubstrateDeveloperTools();
        using var empty = services.BuildServiceProvider();
        Assert(!empty.GetServices<IDeveloperToolProvider>().Any());
        services.AddSubstrateBindingTool().AddSubstrateBindingTool().AddSubstrateLogTool();
        using var provider = services.BuildServiceProvider();
        var tools = provider.GetServices<IDeveloperToolProvider>().ToArray();
        Assert(tools.Length == 2);
        Assert(tools.Single(t => t.Name == "Binding Explorer").CreateView() is BindingView);
    }

    private static void VerifyBindings()
    {
        var first = new ItemModel();
        var second = new ItemModel { Title = "second" };
        var panel = new StackPanel { DataContext = first };
        NameScope.SetNameScope(panel, new NameScope());
        var window = new Window { Content = panel, ShowInTaskbar = false, ShowActivated = false };
        var text = new TextBlock { Name = "Outer" };
        text.SetBinding(TextBlock.TextProperty, "Title");
        panel.Children.Add(text);
        panel.RegisterName(text.Name, text);
        text.SetBinding(FrameworkElement.TagProperty, "Computed");
        var nested = new TextBlock { DataContext = second };
        nested.SetBinding(TextBlock.TextProperty, "Title");
        nested.SetBinding(FrameworkElement.TagProperty, "Missing");
        panel.Children.Add(nested);
        var composite = new TextBlock { Name = "Composite" };
        composite.SetBinding(TextBlock.TextProperty, new MultiBinding
        {
            StringFormat = "{0}-{1}",
            Bindings =
            {
                new Binding("Name") { RelativeSource = RelativeSource.Self },
                new Binding("Text") { ElementName = "Outer" }
            }
        });
        composite.SetBinding(FrameworkElement.TagProperty, new PriorityBinding
        {
            Bindings = { new Binding("Absent"), new Binding("Name") { Source = text } }
        });
        panel.Children.Add(composite);
        var items = new ItemsControl
        {
            ItemsSource = new[] { first, second },
            ItemTemplate = (DataTemplate)XamlReader.Parse("""
                <DataTemplate xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation">
                    <TextBlock Name="ItemLabel" Text="{Binding Title}"/>
                </DataTemplate>
                """)
        };
        panel.Children.Add(items);
        var view = new BindingView { Height = 250 };
        panel.Children.Add(view);
        try
        {
            window.Show();
            RunDispatcherThrough(DispatcherPriority.ApplicationIdle);
            int reads = first.Reads;
            var scan = new BindingInspection();
            scan.Discover(window);
            var rows = scan.Read();
            var titles = rows.Where(r => r.Path == "Title").ToList();
            Assert(rows.Any(r => r.Path == "MultiBinding" && r.TargetValue == "Composite-first"));
            Assert(rows.Any(r => r.Path == "root[0] Name" && r.SourceValue == "Composite"));
            Assert(rows.Any(r => r.Path == "PriorityBinding" && r.TargetValue == "Outer"));
            Assert(rows.Any(r => r.Details.Contains("ElementName Outer") && r.SourceValue == "first"));
            Assert(rows.Single(r => r.Path == "Computed").SourceValue == "Unavailable");
            Assert(reads > 0 && first.Reads == reads);
            Assert(titles.Count == 4);
            Assert(titles.Select(r => r.Source).Distinct().Count() == 2);
            Assert(titles.All(r => r.Context == r.Source && r.SourceValue == r.TargetValue && r.Status == "Active"));
            Assert(rows.Single(r => r.Path == "Missing").Problem);
            Assert(view.Sampling && view.Results.Items.Count > 0);
            first.Title = "changed";
            first.Notify();
            RunDispatcherThrough(DispatcherPriority.ApplicationIdle);
            Assert(scan.Read().Count(r => r.Path == "Title" && r.TargetValue == "changed") == 2);
            var frame = new DispatcherFrame();
            var timeout = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
            timeout.Tick += (_, _) => frame.Continue = false;
            timeout.Start();
            try
            { Dispatcher.PushFrame(frame); }
            finally { timeout.Stop(); }
            view.Query.Text = "changed";
            Assert(view.Results.Items.Cast<BindingRow>().Any(r => r.SourceValue == "changed" && r.TargetValue == "changed"));
            Assert(first.Reads == reads);
            view.Visibility = Visibility.Collapsed;
            Assert(!view.Sampling && view.Results.Items.Count == 0);
            var removed = AddAndRemove(panel, scan);
            RunDispatcherThrough(DispatcherPriority.ApplicationIdle);
            Assert(!scan.Read().Any(r => r.Path == "Title" && r.TargetValue == "temporary"));
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
            Assert(!removed.IsAlive);
            GC.KeepAlive(scan);
        }
        finally { window.Close(); }
        Assert(!view.Sampling);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference AddAndRemove(StackPanel panel, BindingInspection scan)
    {
        var model = new ItemModel { Title = "temporary" };
        var label = new TextBlock { DataContext = model };
        label.SetBinding(TextBlock.TextProperty, "Title");
        panel.Children.Add(label);
        scan.Clear();
        scan.Discover(panel);
        Assert(scan.Read().Any(r => r.TargetValue == "temporary"));
        panel.Children.Remove(label);
        return new WeakReference(model);
    }
}
