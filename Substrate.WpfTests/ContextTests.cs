using Microsoft.Extensions.DependencyInjection;
using Substrate.Core;
using Substrate.PresentationFramework.Controls;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Threading;

namespace Substrate.WpfTests;

internal static partial class Program
{
    private const string Namespaces = """
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:s="clr-namespace:Substrate.PresentationFramework.Controls;assembly=Substrate.PresentationFramework"
        """;

    private sealed class Customer : SubstrateObject
    {
        public string FirstName { get => Get<string>(); set => Set(value); }
        public string Email { get => Get<string>(); set => Set(value); }
        public Customer? SelectedCustomer { get => Get<Customer?>(); set => Set(value); }
        public Customer[] Customers { get; init; } = [];
    }

    private static void VerifyCustomerContexts()
    {
        Assert(typeof(SubstrateLabelledContent).GetCustomAttribute<ContentPropertyAttribute>()?.Name == "Content");
        Assert(SubstrateLabelledContent.ContentProperty.OwnerType == typeof(ContentControl));
        foreach (var useSubstrate in new[] { false, true })
        {
            var host = useSubstrate ? "s:SubstrateLabelledContent" : "Border";
            var label = useSubstrate ? "Label=\"Customer\"" : "";
            var member = useSubstrate ? "Content" : "Child";
            var panel = (StackPanel)XamlReader.Parse($$"""
                <StackPanel {{Namespaces}} x:Name="Root" Tag="named">
                    <{{host}} {{label}}>
                        <TextBox x:Name="Inherited" Text="{Binding FirstName, UpdateSourceTrigger=PropertyChanged}"
                                 Tag="{Binding Tag, ElementName=Root}" />
                    </{{host}}>
                    <{{host}} {{label}}>
                        <StackPanel DataContext="{Binding SelectedCustomer}">
                            <TextBox x:Name="Inside" Text="{Binding FirstName}" />
                            <{{host}} {{label}}><TextBox x:Name="Nested" Text="{Binding Email}" /></{{host}}>
                        </StackPanel>
                    </{{host}}>
                    <StackPanel DataContext="{Binding SelectedCustomer}">
                        <{{host}} {{label}}><TextBox x:Name="Outside" Text="{Binding FirstName}" /></{{host}}>
                    </StackPanel>
                    <ScrollViewer>
                        <{{host}} {{label}}>
                            <{{host}}.{{member}}>
                                <TextBox x:Name="Explicit" Text="{Binding FirstName}"
                                         Tag="{Binding Tag, RelativeSource={RelativeSource AncestorType=StackPanel} }" />
                            </{{host}}.{{member}}>
                        </{{host}}>
                    </ScrollViewer>
                </StackPanel>
                """);
            TextBox Box(string name) => (TextBox)panel.FindName(name);
            using var services = new ServiceCollection().AddTransient(_ => new Customer { FirstName = "DI" }).BuildServiceProvider();
            UserControl root = useSubstrate ? new SubstrateUserControl() : new UserControl();
            root.Content = useSubstrate ? new SubstrateContentControl { Content = panel } : new ContentControl { Content = panel };
            var model = new Customer { FirstName = "root", SelectedCustomer = new() { FirstName = "Ada", Email = "a" } };
            root.DataContext = model;
            RunDispatcherThrough(DispatcherPriority.ContextIdle);
            Layout(root, new Size(400, 400));
            var inherited = Box("Inherited");
            Assert(inherited.Text == "root" && Equals(inherited.Tag, "named") && Equals(Box("Explicit").Tag, "named"));
            Assert(LogicalTreeHelper.GetParent(inherited) == panel.Children[0] && VisualTreeHelper.GetParent(inherited) != null);
            Assert(Box("Inside").Text == "Ada" && Box("Outside").Text == "Ada" && Box("Nested").Text == "a");
            inherited.SetCurrentValue(TextBox.TextProperty, "edit");
            Assert(model.FirstName == "edit" && Box("Explicit").Text == "edit");
            model.SelectedCustomer = new() { FirstName = "Grace", Email = "b" };
            Assert(Box("Inside").Text == "Grace" && Box("Outside").Text == "Grace" && Box("Nested").Text == "b");
            Box("Outside").DataContext = model;
            var next = services.GetRequiredService<Customer>();
            root.DataContext = next;
            Assert(inherited.Text == "DI" && Box("Outside").Text == "edit" && Box("Nested").Text == "");
            next.FirstName = "changed";
            Assert(inherited.Text == "changed" && inherited.DataContext == next);
        }
    }

    private static void VerifyCustomerSelection()
    {
        foreach (var type in new[] { "ListBox", "s:SubstrateListBox" })
        {
            var panel = (StackPanel)XamlReader.Parse($$"""
                <StackPanel {{Namespaces}}>
                    <{{type}} x:Name="List" ItemsSource="{Binding Customers}" SelectedItem="{Binding SelectedCustomer}">
                        <{{type}}.ItemTemplate>
                            <DataTemplate><ItemsControl ItemsSource="{Binding Customers}">
                                <ItemsControl.ItemTemplate>
                                    <DataTemplate><TextBlock Text="{Binding Email}" /></DataTemplate>
                                </ItemsControl.ItemTemplate>
                            </ItemsControl></DataTemplate>
                        </{{type}}.ItemTemplate>
                    </{{type}}>
                    <s:SubstrateLabelledContent Label="Detail">
                        <ContentPresenter x:Name="Detail" Content="{Binding SelectedCustomer}">
                            <ContentPresenter.ContentTemplate>
                                <DataTemplate><TextBox Text="{Binding FirstName}" /></DataTemplate>
                            </ContentPresenter.ContentTemplate>
                        </ContentPresenter>
                    </s:SubstrateLabelledContent>
                </StackPanel>
                """);
            var child = new Customer { Email = "address" };
            var model = new Customer { Customers = [new() { FirstName = "A", Customers = [child] }, new() { FirstName = "B" }] };
            panel.DataContext = model;
            RunDispatcherThrough(DispatcherPriority.ContextIdle);
            var list = (ListBox)panel.FindName("List");
            var detail = (ContentPresenter)panel.FindName("Detail");
            foreach (var index in new[] { 0, 1 })
            {
                list.SelectedIndex = index;
                RunDispatcherThrough(DispatcherPriority.ContextIdle);
                Layout(panel, new Size(400, 350));
                Assert(model.SelectedCustomer == model.Customers[index]);
                var editor = (TextBox)VisualTreeHelper.GetChild(detail, 0);
                Assert(editor.DataContext == model.SelectedCustomer && editor.Text == model.SelectedCustomer!.FirstName);
                if (index == 0)
                {
                    var text = Visuals<TextBlock>(list).Single(t => t.DataContext == child);
                    Assert(text.Text == "address");
                    child.Email = "new";
                    Assert(text.Text == "new");
                }
            }
        }
    }

    private static IEnumerable<T> Visuals<T>(DependencyObject parent) where T : DependencyObject
    {
        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); ++i)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is T match)
                yield return match;
            foreach (var nested in Visuals<T>(child))
                yield return nested;
        }
    }

    private static void VerifyCompositeTemplates()
    {
        var radius = new CornerRadius(13);
        var labelled = new SubstrateLabelledContent { Label = "Name", LabelSpacing = 17, LabelPlacement = Dock.Top, CornerRadius = radius };
        var dock = new SubstrateDockableControl { CornerRadius = radius, Content = 123, ContentStringFormat = "Number {0}" };
        Control[] controls = [labelled, dock, new SubstrateNavigationHost { CornerRadius = radius }, new SubstrateClock { IsRunning = false, CornerRadius = radius }];
        foreach (var control in controls)
        {
            InitializeDetached(control);
            Layout(control, new Size(400, 300));
            Assert(Visuals<Border>(control).First().CornerRadius == radius, control.GetType().Name);
        }
        Assert(((Border)labelled.Template.FindName("Spacer", labelled)).Height == 17);
        Assert(Visuals<TextBlock>(dock).Any(t => t.Text == "Number 123"));
        foreach (Control choice in new Control[] { new SubstrateCheckBox(), new SubstrateRadioButton() })
        {
            InitializeDetached(choice);
            choice.BorderThickness = new Thickness(3);
            Layout(choice, new Size(120, 40));
            Assert(((Border)choice.Template.FindName("Box", choice)).BorderThickness == choice.BorderThickness);
        }
        var tip = new SubstrateToolTip { CornerRadius = radius };
        InitializeDetached(tip);
        Layout(tip, new Size(120, 40));
        Assert(Visuals<Border>(tip).First().CornerRadius == radius);
        var window = new SubstrateWindow { Content = 42, ContentStringFormat = "Value {0}", CornerRadius = radius };
        try
        {
            InitializeDetached(window);
            window.ApplyTemplate();
            var presenter = Visuals<ContentPresenter>(window).Single(p => Equals(p.Content, 42));
            Assert(presenter.ContentStringFormat == window.ContentStringFormat);
            Assert(System.Windows.Shell.WindowChrome.GetWindowChrome(window).CornerRadius == radius, "Window chrome ignored CornerRadius");
        }
        finally { window.Close(); }
    }

    private static void VerifyPropertyInheritance()
    {
        var child = new DerivedProbe();
        var owner = new Probe { Content = child };
        owner.SetValue(Probe.InheritedProperty, 9);
        Assert((int)child.GetValue(Probe.InheritedProperty) == 9);
        owner.Resources["level"] = 3d;
        child.SetResourceReference(Probe.LevelProperty, "level");
        Assert(child.Level == 3);
        owner.Resources["level"] = 8d;
        Assert(child.Level == 8);
        Assert(Task.Run(() =>
        {
            try
            { _ = child.Level; return false; }
            catch (InvalidOperationException) { return true; }
        }).GetAwaiter().GetResult());
    }
}
