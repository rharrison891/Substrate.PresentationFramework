using System.Collections;
using System.Collections.Specialized;
using System.Reflection;

namespace Substrate.Core;

internal sealed record CollectionSource(string Name, MethodInvoker Getter);

public static partial class ObservableProperty
{
    #region Collection Metadata

    internal static CollectionSource[] ResolveCollectionSources(Type owner, out int version)
    {
        var cache = Volatile.Read(ref dependencyCache);
        version = cache.Version;
        if (cache.Collections.TryGetValue(owner, out var sources))
            return sources;
        return DiscoverCollectionSources(owner, out version);
    }

    private static CollectionSource[] DiscoverCollectionSources(Type owner, out int version)
    {
        // Run the initializers once on a cache miss, before taking the lock.
        // A getter-only source may never use the observable storage helpers.
        InitializeOwners(owner);
        lock (RegistrationLock)
        {
            var cache = dependencyCache;
            version = cache.Version;
            if (cache.Collections.TryGetValue(owner, out var sources))
                return sources;

            // Only inspect registered source names. Missing CLR properties remain
            // valid manual notifications. Never invoke a getter under this lock.
            var names = new SortedSet<string>(StringComparer.Ordinal);
            foreach (var registration in ComputedRegistry)
                if (registration.OwnerType.IsAssignableFrom(owner))
                    names.UnionWith(registration.NotifyOn);
            var result = new List<CollectionSource>();
            foreach (var name in names)
            {
                var property = FindSource(owner, name);
                if (property?.GetMethod is { } getter && CanNotify(property.PropertyType))
                    result.Add(new(name, MethodInvoker.Create(getter)));
            }
            sources = result.ToArray();
            cache.Collections.Add(owner, sources);
            return sources;
        }
    }

    private static PropertyInfo? FindSource(Type owner, string name)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public |
            BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
        for (Type? current = owner; current != null && current != typeof(SubstrateObject); current = current.BaseType)
            if (current.GetProperty(name, flags, null, null, Type.EmptyTypes, null) is { } property)
                return property;
        return null;
    }

    private static bool CanNotify(Type type) =>
        typeof(INotifyCollectionChanged).IsAssignableFrom(type) || type == typeof(object) ||
        (!type.IsSealed && typeof(IEnumerable).IsAssignableFrom(type));

    #endregion
}

/// <summary>Tracks the current publishers of one instance while it has listeners.</summary>
internal sealed class CollectionObservation
{
    #region Fields

    private readonly SubstrateObject owner;
    private CollectionSource[] sources;
    private readonly List<Subscription> subscriptions = [];

    #endregion

    #region Constructors

    public CollectionObservation(SubstrateObject owner, CollectionSource[] sources)
    {
        this.owner = owner;
        this.sources = sources;
        try
        {
            Refresh("", []);
        }
        catch
        {
            Detach();
            throw;
        }
    }

    #endregion

    #region Observation

    public void UpdateSources(CollectionSource[] current)
    {
        // Registrations only add sources. Unrelated registrations should
        // neither reread existing getters nor detach live subscriptions.
        if (sources.Length == current.Length)
            return;
        int previous = 0;
        foreach (var source in current)
        {
            if (previous < sources.Length && sources[previous].Name == source.Name)
                previous++;
            else
                Reconnect(source.Name, source.Getter.Invoke(owner) as INotifyCollectionChanged);
        }
        sources = current;
    }

    // Empty denotes a broadcast. Null denotes a membership change, where
    // only downstream collection-valued getters might have changed identity.
    public void Refresh(string? name, string[] dependencies)
    {
        foreach (var source in sources)
        {
            if (name != "" && source.Name != name && !dependencies.Contains(source.Name))
                continue;
            var value = source.Getter.Invoke(owner) as INotifyCollectionChanged;
            Reconnect(source.Name, value);
        }
    }

    private void Reconnect(string name, INotifyCollectionChanged? value)
    {
        Subscription? previous = null;
        Subscription? next = null;
        foreach (var subscription in subscriptions)
        {
            if (subscription.HasSource(name))
                previous = subscription;
            if (ReferenceEquals(subscription.Publisher, value))
                next = subscription;
        }
        if (previous != null)
        {
            if (previous == next)
                return;
            previous.RemoveSource(name);
            if (!previous.HasSources)
            {
                subscriptions.Remove(previous);
                previous.Detach();
            }
        }

        if (next != null)
            next.AddSource(name);
        else if (value != null)
            subscriptions.Add(new Subscription(owner, value, name));
    }

    public void Detach()
    {
        foreach (var subscription in subscriptions)
            subscription.Detach();
        subscriptions.Clear();
    }

    #endregion

    #region Weak Subscription

    // The publisher may outlive every subscriber to the model. Keep only a
    // weak link back, and ignore callbacks already queued before detachment.
    private sealed class Subscription
    {
        private readonly WeakReference<SubstrateObject> target;
        private string[] names;
        private string[]? dependencies;
        private int version;

        public INotifyCollectionChanged? Publisher { get; private set; }
        public bool HasSources => names.Length > 0;

        public Subscription(SubstrateObject owner, INotifyCollectionChanged publisher, string name)
        {
            target = new(owner);
            names = [name];
            Publisher = publisher;
            publisher.CollectionChanged += Changed;
        }

        public bool HasSource(string name) => names.Contains(name);

        public void AddSource(string name)
        {
            names = [.. names, name];
            Array.Sort(names, StringComparer.Ordinal);
            dependencies = null;
        }

        public void RemoveSource(string name)
        {
            names = names.Length == 1 ? [] : Array.FindAll(names, source => source != name);
            dependencies = null;
        }

        public void Detach()
        {
            var publisher = Publisher;
            Publisher = null;
            if (publisher != null)
                publisher.CollectionChanged -= Changed;
        }

        private void Changed(object? sender, NotifyCollectionChangedEventArgs args)
        {
            if (Publisher == null)
                return;
            if (!target.TryGetTarget(out var owner))
            {
                Detach();
                return;
            }

            int current = ObservableProperty.RegistrationVersion;
            if (dependencies == null || current != version)
            {
                dependencies = ObservableProperty.ResolveCollectionDependencies(owner.GetType(), names);
                version = current;
            }
            owner.NotifyCollectionDependants(dependencies);
        }
    }

    #endregion
}
