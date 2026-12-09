using System.Windows;

namespace Substrate.PresentationFramework.Controls;

public partial class SubstrateComboBox
{
    protected override DependencyObject GetContainerForItemOverride() => new SubstrateComboBoxItem();
}

public partial class SubstrateTabControl
{
    protected override DependencyObject GetContainerForItemOverride() => new SubstrateTabItem();
}

public partial class SubstrateTreeView
{
    protected override DependencyObject GetContainerForItemOverride() => new SubstrateTreeViewItem();
}

public partial class SubstrateTreeViewItem
{
    protected override DependencyObject GetContainerForItemOverride() => new SubstrateTreeViewItem();
}
