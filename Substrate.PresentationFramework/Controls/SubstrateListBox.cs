using System.Windows;

namespace Substrate.PresentationFramework.Controls;

public partial class SubstrateListBox
{
    protected override DependencyObject GetContainerForItemOverride()
    {
        return new SubstrateListBoxItem();
    }
}