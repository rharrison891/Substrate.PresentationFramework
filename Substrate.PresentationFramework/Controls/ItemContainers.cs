using System.Windows;

namespace Substrate.PresentationFramework.Controls;

public partial class SubstrateComboBox
{
    /// <inheritdoc/>
    protected override DependencyObject GetContainerForItemOverride() => new SubstrateComboBoxItem();
}

public partial class SubstrateTabControl
{
    /// <inheritdoc/>
    protected override DependencyObject GetContainerForItemOverride() => new SubstrateTabItem();
}

public partial class SubstrateTreeView
{
    /// <inheritdoc/>
    protected override DependencyObject GetContainerForItemOverride() => new SubstrateTreeViewItem();
}

public partial class SubstrateTreeViewItem
{
    /// <inheritdoc/>
    protected override DependencyObject GetContainerForItemOverride() => new SubstrateTreeViewItem();
}
