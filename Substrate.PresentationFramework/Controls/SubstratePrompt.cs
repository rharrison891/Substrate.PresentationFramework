using Substrate.PresentationFramework.Properties;
using System.Windows;

namespace Substrate.PresentationFramework.Controls;

/// <summary>Extends the dialog with a text editor for the response.</summary>
public class SubstratePrompt : SubstrateDialog
{
    static SubstratePrompt()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(SubstratePrompt),
            new FrameworkPropertyMetadata(
                typeof(SubstratePrompt)));
    }

    /// <summary>Identifies the <see cref="InputText"/> dependency property.</summary>
    public static readonly DependencyProperty InputTextProperty =
        Property.Register<string, SubstratePrompt>(
            defaultValue: string.Empty);

    /// <summary>Gets or sets the current response text.</summary>
    public string InputText
    {
        get => Get<string>();
        set => Set(value);
    }
}
