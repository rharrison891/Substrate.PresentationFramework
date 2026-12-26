using Substrate.DeveloperTools.Providers;
using Substrate.PresentationFramework.Icons;
using System.Windows;

namespace Substrate.DeveloperTools.Models;

/// <summary>Wraps a provider and caches its view on first access.</summary>
public sealed class DeveloperToolEntry
{
    private readonly IDeveloperToolProvider _provider;

    private FrameworkElement? _view;

    /// <summary>Creates an entry without constructing the tool view.</summary>
    public DeveloperToolEntry(IDeveloperToolProvider provider)
    {
        _provider = provider;
    }

    /// <summary>Gets the tool name shown in the console.</summary>
    public string Name => _provider.Name;

    /// <summary>Gets the tool description.</summary>
    public string Description => _provider.Description;

    /// <summary>Gets the grouping category.</summary>
    public string Category => _provider.Category;

    /// <summary>Gets the icon shown beside the tool.</summary>
    public IconDescriptor Icon => _provider.Icon;

    /// <summary>Gets the provider sort order.</summary>
    public int Order => _provider.Order;

    /// <summary>Gets the cached view, creating it on first access.</summary>
    public FrameworkElement View =>
        _view ??= _provider.CreateView();

    /// <summary>Returns the tool name.</summary>
    public override string ToString() => Name;
}
