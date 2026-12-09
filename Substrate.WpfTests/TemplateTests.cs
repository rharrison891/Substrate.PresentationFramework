using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using Substrate.Core;
using Substrate.PresentationFramework.Controls;
using Substrate.PresentationFramework.Icons;

namespace Substrate.WpfTests;

internal static partial class Program
{
    private static void VerifyGeneratedStyles()
    {
        var dictionary = new ResourceDictionary
        {
            Source = new Uri("/Substrate.PresentationFramework;component/Themes/Generic.xaml", UriKind.Relative)
        };
        var generated = dictionary.MergedDictionaries.Single(part =>
            part.Source.OriginalString.EndsWith("/Generated/DefaultStyles.xaml", StringComparison.Ordinal));
        var keys = generated.Keys.OfType<Type>().ToArray();
        Assert(keys.Length == 59, $"Expected 59 generated style keys, found {keys.Length}.");
        foreach (var key in keys)
            Assert(dictionary[key] is Style style && style.TargetType == key, $"Missing default style for {key.Name}.");
    }

    private static void VerifyEditors()
    {
        var box = new SubstrateTextBox
        {
            AcceptsReturn = true,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            Height = 42,
            CornerRadius = new CornerRadius(9)
        };
        var rich = new SubstrateRichTextBox { Height = 64 };
        var window = new Window { ShowInTaskbar = false, Width = 320, Height = 200 };
        window.Content = new StackPanel { Children = { box, rich } };
        var model = new EditorModel { Text = "start" };
        box.SetBinding(TextBox.TextProperty, new Binding(nameof(EditorModel.Text))
        {
            Source = model, Mode = BindingMode.TwoWay, UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
        });
        try
        {
            window.Show();
            Pump();
            var border = (Border)box.Template.FindName("EditorBorder", box);
            var scroll = (ScrollViewer)box.Template.FindName("PART_ContentHost", box);
            Assert(border.CornerRadius == box.CornerRadius && !scroll.Focusable);
            Assert(box.Text == "start");
            box.SelectAll();
            box.SelectedText = string.Join(Environment.NewLine, Enumerable.Range(1, 20));
            Pump();
            Assert(model.Text == box.Text && box.IsUndoEnabled && box.CanUndo);
            box.ScrollToEnd();
            Pump();
            Assert(box.VerticalOffset > 0 && BindingOperations.IsDataBound(box, TextBox.TextProperty));
            box.Undo();
            Pump();
            Assert(model.Text == "start");

            Assert(rich.Template.FindName("PART_ContentHost", rich) is ScrollViewer);
            rich.AppendText("Formatted");
            rich.SelectAll();
            rich.Selection.ApplyPropertyValue(TextElement.FontWeightProperty, FontWeights.Bold);
            Assert(Equals(rich.Selection.GetPropertyValue(TextElement.FontWeightProperty), FontWeights.Bold));
        }
        finally
        {
            window.Close();
        }
    }

    private static void VerifyButtonsAndTabs()
    {
        var button = new SubstrateButton { Content = "_Apply" };
        var repeat = new SubstrateRepeatButton { Content = "_Repeat" };
        var toggle = new SubstrateToggleButton { Content = "_Toggle" };
        var iconSelector = new RecordingTemplateSelector();
        var iconButton = new IconButton
        {
            Icon = IconFonts.Material.Search,
            Content = "_Search",
            ContentTemplateSelector = iconSelector
        };
        var headerSelector = new RecordingTemplateSelector();
        var contentSelector = new RecordingTemplateSelector();
        var second = new SubstrateTabItem
        {
            Header = "Second",
            HeaderTemplateSelector = headerSelector,
            Content = "Selected content",
            ContentTemplateSelector = contentSelector
        };
        var tabs = new SubstrateTabControl { Items = { "First", second } };
        var window = new Window
        {
            ShowInTaskbar = false,
            Width = 400,
            Height = 340,
            Content = new StackPanel { Children = { button, repeat, toggle, iconButton, tabs } }
        };
        try
        {
            window.Show();
            Pump();
            foreach (var control in new ButtonBase[] { button, repeat, toggle })
                Assert(control.Template.FindName("Root", control) is Border, control.GetType().Name);

            int clicks = 0;
            button.Click += (_, _) => clicks++;
            var buttonPeer = UIElementAutomationPeer.CreatePeerForElement(button);
            ((IInvokeProvider)buttonPeer.GetPattern(PatternInterface.Invoke)).Invoke();
            var togglePeer = UIElementAutomationPeer.CreatePeerForElement(toggle);
            ((IToggleProvider)togglePeer.GetPattern(PatternInterface.Toggle)).Toggle();
            Pump();
            Assert(clicks == 1 && toggle.IsChecked == true);
            Assert(iconButton.Template.FindName("PART_Icon", iconButton) is IconBlock
                && Equals(iconSelector.LastItem, iconButton.Content));

            Assert(tabs.ItemContainerGenerator.ContainerFromIndex(0) is SubstrateTabItem);
            tabs.SelectedIndex = 1;
            Pump();
            var host = (ContentPresenter)tabs.Template.FindName("PART_SelectedContentHost", tabs);
            Assert(Equals(host.Content, second.Content) && host.ContentTemplateSelector == contentSelector);
            Assert(Equals(contentSelector.LastItem, second.Content) && Equals(headerSelector.LastItem, second.Header));
            var headers = (ItemsPresenter)tabs.Template.FindName("HeaderPanel", tabs);
            foreach (var dock in new[] { Dock.Left, Dock.Right, Dock.Bottom, Dock.Top })
            {
                tabs.TabStripPlacement = dock;
                Pump();
                Assert(DockPanel.GetDock(headers) == dock && tabs.SelectedIndex == 1);
            }
        }
        finally
        {
            window.Close();
        }
    }

    private static void VerifyItemsControls()
    {
        var list = new SubstrateListBox
        {
            Height = 160,
            ItemsSource = Enumerable.Range(0, 1000),
            ItemContainerStyleSelector = new RecordingStyleSelector()
        };
        var child = new TreeNode([]);
        var root = new TreeNode([child]);
        var tree = new SubstrateTreeView
        {
            Height = 160,
            ItemsSource = Enumerable.Repeat(root, 1).Concat(Enumerable.Range(0, 500).Select(_ => new TreeNode([]))),
            ItemTemplate = new HierarchicalDataTemplate(typeof(TreeNode))
            {
                VisualTree = new FrameworkElementFactory(typeof(TextBlock)),
                ItemsSource = new Binding(nameof(TreeNode.Children))
            }
        };
        VirtualizingPanel.SetIsVirtualizing(tree, true);
        VirtualizingPanel.SetVirtualizationMode(tree, VirtualizationMode.Recycling);
        var window = new Window
        {
            ShowInTaskbar = false,
            Width = 400,
            Height = 420,
            Content = new StackPanel { Children = { list, tree } }
        };
        try
        {
            window.Show();
            Pump();

            var listItem = (SubstrateListBoxItem)list.ItemContainerGenerator.ContainerFromIndex(0);
            Assert(listItem is { MinHeight: 32 } && listItem.Template.FindName("Root", listItem) is Border);
            Assert(list.ItemContainerGenerator.ContainerFromIndex(999) is null);
            list.SelectedIndex = 999;
            list.ScrollIntoView(list.SelectedItem);
            Pump();
            Assert(list.ItemContainerGenerator.ContainerFromIndex(999) is ListBoxItem { IsSelected: true });

            var treeItem = (SubstrateTreeViewItem)tree.ItemContainerGenerator.ContainerFromItem(root);
            Assert(treeItem.Template.FindName("PART_Header", treeItem) is ContentPresenter);
            Assert(tree.ItemContainerGenerator.ContainerFromIndex(500) is null);
            var peer = UIElementAutomationPeer.CreatePeerForElement(treeItem);
            var expandCollapse = (IExpandCollapseProvider)peer.GetPattern(PatternInterface.ExpandCollapse);
            expandCollapse.Expand();
            Pump();
            Assert(treeItem.IsExpanded && treeItem.Template.FindName("Expander", treeItem) is ToggleButton { IsChecked: true });
            var childContainer = (SubstrateTreeViewItem)treeItem.ItemContainerGenerator.ContainerFromItem(child);
            Assert(childContainer is not null);
            childContainer!.IsSelected = true;
            Assert(ReferenceEquals(tree.SelectedItem, child));
            expandCollapse.Collapse();
            Pump();
            Assert(!treeItem.IsExpanded && !childContainer.IsVisible);
        }
        finally
        {
            window.Close();
        }
    }

    private static void VerifyDeferredBinding()
    {
        var model = new EditorModel { Text = "saved" };
        var box = new SubstrateModernTextBox { EditMode = ModernTextEditMode.Deferred };
        box.SetBinding(SubstrateModernTextBox.CommittedTextProperty, new Binding(nameof(EditorModel.Text)) { Source = model });
        Assert(box.Text == "saved");
        box.SetCurrentValue(TextBox.TextProperty, "new value");
        Assert(model.Text == "saved" && box.ConfirmEdit() && model.Text == "new value");
        box.SetCurrentValue(TextBox.TextProperty, "discard this");
        box.CancelEdit();
        Assert(box.Text == model.Text && !box.HasPendingChanges
            && BindingOperations.IsDataBound(box, SubstrateModernTextBox.CommittedTextProperty));
        model.Text = "from the source";
        Pump();
        Assert(box.Text == "from the source");
    }

    private static void VerifyComboBox()
    {
        var selector = new RecordingStyleSelector();
        var combo = new SubstrateComboBox
        {
            Items = { "First", "Second" },
            SelectedIndex = 1,
            ItemContainerStyleSelector = selector
        };
        ScrollViewer.SetHorizontalScrollBarVisibility(combo, ScrollBarVisibility.Disabled);
        var window = new Window { Content = combo, Width = 300, Height = 200, ShowInTaskbar = false };
        try
        {
            window.Show();
            Pump();
            var popup = (Popup)combo.Template.FindName("PART_Popup", combo);
            var selection = (ContentPresenter)combo.Template.FindName("SelectionPresenter", combo);
            Assert(Equals(selection.Content, "Second"));
            combo.IsDropDownOpen = true;
            Pump();
            var viewer = (ScrollViewer)combo.Template.FindName("DropDownScrollViewer", combo);
            Assert(popup.IsOpen && viewer.HorizontalScrollBarVisibility == ScrollBarVisibility.Disabled);
            var selected = (SubstrateComboBoxItem)combo.ItemContainerGenerator.ContainerFromIndex(1);
            Assert(selected is { IsSelected: true, MinHeight: 32 } && selected.Template.FindName("Root", selected) is Border);
            combo.IsDropDownOpen = false;

            combo.IsEditable = true;
            Pump();
            var editor = (TextBox)combo.Template.FindName("PART_EditableTextBox", combo);
            Assert(editor.Text == "Second" && editor.Visibility == Visibility.Visible);
            editor.SelectAll();
            editor.SelectedText = "Custom";
            Pump();
            Assert(combo.Text == "Custom");
        }
        finally
        {
            window.Close();
        }
    }

    private static void VerifyExpander()
    {
        var selector = new RecordingTemplateSelector();
        var expander = new SubstrateExpander { Header = "Header", HeaderTemplateSelector = selector, Content = "Body" };
        var window = new Window { Content = expander, Width = 300, Height = 200, ShowInTaskbar = false };
        try
        {
            window.Show();
            Pump();
            var header = (ToggleButton)expander.Template.FindName("HeaderSite", expander);
            var body = (ContentPresenter)expander.Template.FindName("Body", expander);
            Assert(Equals(selector.LastItem, expander.Header) && body.Visibility == Visibility.Collapsed);
            var peer = UIElementAutomationPeer.CreatePeerForElement(expander);
            var expandCollapse = (IExpandCollapseProvider)peer.GetPattern(PatternInterface.ExpandCollapse);
            expandCollapse.Expand();
            Assert(header.IsChecked == true && body.Visibility == Visibility.Visible);
            foreach (var direction in new[] { ExpandDirection.Up, ExpandDirection.Left, ExpandDirection.Right, ExpandDirection.Down })
            {
                expander.ExpandDirection = direction;
                var expected = direction switch
                {
                    ExpandDirection.Up => Dock.Bottom,
                    ExpandDirection.Left => Dock.Right,
                    ExpandDirection.Right => Dock.Left,
                    _ => Dock.Top
                };
                Assert(DockPanel.GetDock(header) == expected, direction.ToString());
            }
            expandCollapse.Collapse();
            Assert(header.IsChecked == false && body.Visibility == Visibility.Collapsed);
        }
        finally
        {
            window.Close();
        }
    }

    private sealed class PressedButtonProbe : SubstrateButton
    {
        public void SetPressed() => IsPressed = true;
    }

    private sealed class EditorModel : SubstrateObject
    {
        public string Text { get => Get<string>(); set => Set(value); }
    }

    private sealed record TreeNode(IReadOnlyList<TreeNode> Children);

    private sealed class RecordingTemplateSelector : DataTemplateSelector
    {
        public object? LastItem { get; private set; }

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            LastItem = item;
            return new DataTemplate { VisualTree = new FrameworkElementFactory(typeof(TextBlock)) };
        }
    }

    private sealed class RecordingStyleSelector : StyleSelector
    {
        private readonly Style _style = new(typeof(ListBoxItem)) { Setters = { new Setter(FrameworkElement.MinHeightProperty, 32d) } };

        public override Style SelectStyle(object item, DependencyObject container) => _style;
    }
}
