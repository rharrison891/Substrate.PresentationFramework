using Substrate.PresentationFramework.Icons;
using System.Windows;

namespace Substrate.DeveloperTools.Providers;

/// <summary>
/// Provides a navigable tool within the developer console.
/// </summary>
public interface IDeveloperToolProvider
{
    string Name { get; }

    string Description { get; }

    string Category { get; }

    IconDescriptor Icon { get; }

    int Order { get; }

    FrameworkElement CreateView();
}