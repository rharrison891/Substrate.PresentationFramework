using Substrate.PresentationFramework.Properties;
using System.Windows;

namespace Substrate.PresentationFramework.Controls;

public class SubstratePrompt : SubstrateDialog
{
    #region Constructors

    static SubstratePrompt()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(SubstratePrompt),
            new FrameworkPropertyMetadata(
                typeof(SubstratePrompt)));
    }

    #endregion

    #region Dependency Properties

    public static readonly DependencyProperty InputTextProperty =
        Property.Register<string, SubstratePrompt>(
            defaultValue: string.Empty);

    #endregion

    #region Properties

    public string InputText
    {
        get => Get<string>();
        set => Set(value);
    }

    #endregion
}