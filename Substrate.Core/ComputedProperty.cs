using System.Collections.Concurrent;
using System.Collections.Immutable;
using System.Runtime.CompilerServices;

namespace Substrate.Core;

/// <summary>Describes a CLR getter whose value may change when any listed source changes.</summary>
/// <param name="OwnerType">The registering type. Its derived types inherit this registration.</param>
/// <param name="Name">The computed property's normalized, case-sensitive name.</param>
/// <param name="NotifyOn">Direct source names. Registration returns an immutable snapshot in first-seen order.</param>
/// <remarks>Constructing or copying a record does not register it. Core does not cache computed results.</remarks>
public sealed record ComputedProperty(Type OwnerType, string Name, IReadOnlyList<string> NotifyOn);

public static partial class ObservableProperty
{
    // Only access the registry under RegistrationLock. Version zero means no
    // computed properties have ever been registered.
    private static readonly List<ComputedProperty> ComputedRegistry = new();
    private static DependencyCache dependencyCache = new(0);

    private sealed class DependencyCache(int version)
    {
        public int Version { get; } = version;
        public ConcurrentDictionary<(Type Owner, string Source), string[]> Dependencies { get; } = new();
        public ConditionalWeakTable<Type, CollectionSource[]> Collections { get; } = new();
    }

    internal static int RegistrationVersion => Volatile.Read(ref dependencyCache).Version;

    /// <summary>Registers the direct sources of a computed getter for this owner and its descendants.</summary>
    /// <typeparam name="TOwner">The type declaring the getter.</typeparam>
    /// <param name="notifyOn">One or more stored, computed or manually notified source names.
    /// Duplicates are ignored after normalization. Sources may be registered later.</param>
    /// <param name="name">Computed name, usually inferred from a static field. One terminal
    /// Property suffix is removed from this name and each source name.</param>
    /// <returns>The shared registration. Changes to the input array cannot affect it.</returns>
    /// <remarks>
    /// Register once in a static field initializer. Each change raises the source first, then
    /// each reachable getter once in deterministic topological order. A notification indicates
    /// a possible change even when the getter still returns an equal value. Longer cycles
    /// throw when a source that reaches them is resolved. While PropertyChanged has listeners,
    /// collection sources implementing <see cref="System.Collections.Specialized.INotifyCollectionChanged"/>
    /// also notify their dependants on membership or ordering changes. Item properties are not observed.
    /// </remarks>
    /// <exception cref="ArgumentNullException">The array or a name is null.</exception>
    /// <exception cref="ArgumentException">No sources, a blank name, a self-reference, or a name
    /// already registered on this owner, a base type or a derived type.</exception>
    public static ComputedProperty RegisterComputed<TOwner>(string[] notifyOn, [CallerMemberName] string name = "")
        where TOwner : SubstrateObject
    {
        name = Normalize(name);
        ArgumentNullException.ThrowIfNull(notifyOn);
        if (notifyOn.Length == 0)
            throw new ArgumentException("At least one source is required.", nameof(notifyOn));

        var sources = notifyOn.Select(Normalize).Distinct(StringComparer.Ordinal).ToImmutableArray();
        if (sources.Contains(name, StringComparer.Ordinal))
            throw new ArgumentException($"{name} cannot depend on itself.", nameof(notifyOn));

        var owner = typeof(TOwner);
        var property = new ComputedProperty(owner, name, sources);
        lock (RegistrationLock)
        {
            if (HasComputedConflict(owner, name) ||
                Registry.Any(entry => entry.Key.Name == name && Related(owner, entry.Key.Owner)))
            {
                throw new ArgumentException(
                    $"Property {owner.FullName}.{name} is already registered in this hierarchy.", nameof(name));
            }

            ComputedRegistry.Add(property);
            // An in-flight notification may finish on its previous snapshot. Publishing
            // a new cache invalidates inherited plans too, including cached empty results.
            Volatile.Write(ref dependencyCache, new DependencyCache(RegistrationVersion + 1));
        }
        return property;
    }

    private static bool HasComputedConflict(Type owner, string name) =>
        ComputedRegistry.Exists(property => property.Name == name && Related(owner, property.OwnerType));

    // Static initializers and late registrations can arrive in either order. Siblings
    // cannot occur in the same class hierarchy of a concrete instance.
    private static bool Related(Type first, Type second) =>
        first.IsAssignableFrom(second) || second.IsAssignableFrom(first);

    // Both callers have initialized the owner chain. Never run user code under the
    // registration lock. Published arrays stay private and are never modified.
    internal static string[] ResolveDependencies(Type owner, string source)
    {
        var cache = Volatile.Read(ref dependencyCache);
        if (cache.Version == 0 || string.IsNullOrEmpty(source))
            return [];

        var key = (owner, source);
        if (cache.Dependencies.TryGetValue(key, out var dependencies))
            return dependencies;

        lock (RegistrationLock)
        {
            // Registration could have replaced the cache while we waited.
            cache = dependencyCache;
            if (!cache.Dependencies.TryGetValue(key, out dependencies))
                cache.Dependencies[key] = dependencies = BuildDependencies(owner, [source]);
            return dependencies;
        }
    }

    // Multiple properties can expose the same publisher. Start one traversal
    // from all their outgoing edges so shared targets run once, in graph order.
    internal static string[] ResolveCollectionDependencies(Type owner, string[] sources)
    {
        if (sources.Length == 1)
            return ResolveDependencies(owner, sources[0]);
        lock (RegistrationLock)
            return BuildDependencies(owner, sources);
    }

    private static string[] BuildDependencies(Type owner, ReadOnlySpan<string> sources)
    {
        var graph = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        foreach (var property in ComputedRegistry)
        {
            if (!property.OwnerType.IsAssignableFrom(owner))
                continue;

            foreach (var dependency in property.NotifyOn)
            {
                if (!graph.TryGetValue(dependency, out var targets))
                    graph.Add(dependency, targets = []);
                targets.Add(property.Name);
            }
        }
        if (sources.Length == 1 && !graph.ContainsKey(sources[0]))
            return [];

        // Reverse DFS postorder puts every source before all its dependants. Explicit
        // exit markers distinguish an active ancestor (cycle) from a finished diamond
        // branch without consuming a call frame for every link in a generated chain.
        var completed = new HashSet<string>(StringComparer.Ordinal);
        var active = new HashSet<string>(StringComparer.Ordinal);
        var pending = new Stack<(string Name, bool Exit)>();
        var result = new List<string>();
        for (int i = sources.Length - 1; i >= 0; i--)
            PushTargets(sources[i]);
        while (pending.TryPop(out var step))
        {
            var name = step.Name;
            if (step.Exit)
            {
                active.Remove(name);
                completed.Add(name);
                result.Add(name);
                continue;
            }

            if (completed.Contains(name))
                continue;
            if (!active.Add(name))
                throw new InvalidOperationException($"Circular computed property dependency: {owner.FullName}.{name}");

            pending.Push((name, true));
            PushTargets(name);
        }
        result.Reverse();
        return result.ToArray();

        void PushTargets(string name)
        {
            if (!graph.TryGetValue(name, out var targets))
                return;
            targets.Sort(StringComparer.Ordinal);
            for (int i = targets.Count - 1; i >= 0; i--)
                pending.Push((targets[i], false));
        }
    }
}
