using Substrate.DeveloperTools.Providers;
using Substrate.PresentationFramework.Icons;
using System.Windows;

namespace Substrate.DeveloperTools.Models;

public sealed class DeveloperToolEntry
{
    #region Fields

    private readonly IDeveloperToolProvider _provider;

    private FrameworkElement? _view;

    #endregion

    #region Constructors

    public DeveloperToolEntry(IDeveloperToolProvider provider)
    {
        _provider = provider;
    }

    #endregion

    #region Properties

    public string Name => _provider.Name;

    public string Description => _provider.Description;

    public string Category => _provider.Category;

    public IconDescriptor Icon => _provider.Icon;

    public int Order => _provider.Order;

    public FrameworkElement View =>
        _view ??= _provider.CreateView();

    #endregion

    public override string ToString() => Name;
}