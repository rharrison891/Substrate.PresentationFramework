using Substrate.Core;
using Substrate.DeveloperTools.Models;
using Substrate.DeveloperTools.Providers;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Data;

namespace Substrate.DeveloperTools.ViewModels;

/// <summary>Filters available developer tools and tracks the active view.</summary>
public class DeveloperConsoleViewModel : SubstrateObject
{
    /// <summary>Identifies the option that disables category filtering.</summary>
    public const string AllCategories = "All";

    #region Constructors

    /// <summary>Builds the tool list from the available providers.</summary>
    public DeveloperConsoleViewModel(
        IEnumerable<IDeveloperToolProvider> providers)
    {
        Entries = new(
            providers
                .OrderBy(p => p.Order)
                .ThenBy(p => p.Name)
                .Select(p => new DeveloperToolEntry(p)));

        Categories = new(
            Entries
                .Select(e => e.Category)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(c => c));

        Categories.Insert(0, AllCategories);

        FilteredEntries = new ListCollectionView(Entries)
        {
            Filter = FilterEntry
        };

        SelectedCategory = AllCategories;
        SearchText = string.Empty;

        SelectedEntry = Entries.FirstOrDefault();
    }

    #endregion

    #region Collections

    /// <summary>Gets the full set of tool entries.</summary>
    public ObservableCollection<DeveloperToolEntry> Entries { get; }

    /// <summary>Gets the available category filters.</summary>
    public ObservableCollection<string> Categories { get; }

    /// <summary>Gets the entries matching the current filters.</summary>
    public ICollectionView FilteredEntries { get; }

    #endregion

    #region Properties

    /// <summary>Gets or sets the tool search query.</summary>
    public string SearchText
    {
        get => Get<string>();
        set
        {
            Set(value);
            RefreshFilter();
        }
    }

    /// <summary>Gets or sets the category filter.</summary>
    public string SelectedCategory
    {
        get => Get<string>();
        set
        {
            Set(value);
            RefreshFilter();
        }
    }

    /// <summary>Gets or sets the active tool.</summary>
    public DeveloperToolEntry? SelectedEntry
    {
        get => Get<DeveloperToolEntry>();
        set
        {
            Set(value);

            CurrentView = value?.View;
        }
    }

    /// <summary>Gets the view for the active tool.</summary>
    public FrameworkElement? CurrentView
    {
        get => Get<FrameworkElement>();
        private set => Set(value);
    }

    #endregion

    #region Filtering

    private bool FilterEntry(object item)
    {
        if (item is not DeveloperToolEntry entry)
            return false;

        var category = SelectedCategory;

        if (!string.IsNullOrWhiteSpace(category) &&
            category != AllCategories &&
            !string.Equals(
                entry.Category,
                category,
                StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        var search = SearchText;

        if (string.IsNullOrWhiteSpace(search))
            return true;

        return Contains(entry.Name, search)
            || Contains(entry.Description, search)
            || Contains(entry.Category, search);
    }

    private static bool Contains(string value, string search)
    {
        return value.Contains(
            search,
            StringComparison.OrdinalIgnoreCase);
    }

    private void RefreshFilter()
    {
        FilteredEntries.Refresh();

        if (SelectedEntry is not null &&
            FilteredEntries.Contains(SelectedEntry))
        {
            return;
        }

        SelectedEntry = FilteredEntries
            .Cast<DeveloperToolEntry>()
            .FirstOrDefault();
    }

    #endregion
}
