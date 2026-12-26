using Substrate.PresentationFramework.Icons;
using System.Windows;

namespace Substrate.DeveloperTools.Providers;

/// <summary>
/// Provides a navigable tool within the developer console.
/// </summary>
public interface IDeveloperToolProvider
{
    /// <summary>Gets the display name in the tool list.</summary>
    string Name { get; }

    /// <summary>Gets the description used to identify the tool.</summary>
    string Description { get; }

    /// <summary>Gets the category used to group tools.</summary>
    string Category { get; }

    /// <summary>Gets the glyph displayed with the tool.</summary>
    IconDescriptor Icon { get; }

    /// <summary>Gets the sort key within the tool list.</summary>
    int Order { get; }

    /// <summary>Creates the visual content hosted by the console.</summary>
    FrameworkElement CreateView();
}
