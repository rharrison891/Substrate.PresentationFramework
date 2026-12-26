using System.Collections.ObjectModel;

namespace Substrate.Core;

/// <summary>Provides helpers for populating observable collections.</summary>
public static class CollectionExtensions
{
    /// <summary>
    /// Creates an observable collection from the supplied sequence.
    /// </summary>
    public static ObservableCollection<T> ToObservableCollection<T>(
        this IEnumerable<T> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return new ObservableCollection<T>(source);
    }

    /// <summary>Snapshots the sequence and adds its elements in order, raising individual collection notifications.</summary>
    public static void AddRange<T>(
        this ObservableCollection<T> collection,
        IEnumerable<T> items)
    {
        ArgumentNullException.ThrowIfNull(collection);
        ArgumentNullException.ThrowIfNull(items);

        foreach (var item in items.ToArray())
            collection.Add(item);
    }
}
