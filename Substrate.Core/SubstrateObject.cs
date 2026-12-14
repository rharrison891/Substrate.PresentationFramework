using System.Collections.Concurrent;
using System.ComponentModel;
using System.Runtime.CompilerServices;
namespace Substrate.Core;

/// <summary>Typed registration metadata; values live only in each observable object.</summary>
public sealed record ObservableProperty<T>(T? DefaultValue, Action<object, T, T>? Changing,
    Action<object, T, T>? Changed, Func<object, T, T>? Coerce, Predicate<T>? Validate);

public sealed record ComputedProperty(Type OwnerType, string Name, IReadOnlyList<string> NotifyOn);

/// <summary>Owner/name registry. Never stores observable object instances.</summary>
public static class ObservableProperty
{
    private static readonly ConcurrentDictionary<(Type, string), object> Registry = new();
    private static readonly object RegistrationLock = new();
    /// <summary>Registers shared metadata once on the owner. Keep mutable instance defaults in the owning object.</summary>
    public static ObservableProperty<T> Register<T, TOwner>(T? defaultValue = default,
        Action<TOwner, T, T>? changing = null, Action<TOwner, T, T>? changed = null,
        Func<TOwner, T, T>? coerce = null, Predicate<T>? validate = null,
        PropertyCallbacks callbacks = PropertyCallbacks.None, [CallerMemberName] string name = "") where TOwner : SubstrateObject
    {
        name = Normalize(name); CallbackResolver.Check(callbacks);
        if (callbacks.HasFlag(PropertyCallbacks.Changing)) { if (changing != null) throw new ArgumentException("Changing supplied twice."); changing = CallbackResolver.Resolve<Action<TOwner, T, T>>(typeof(TOwner), $"On{name}Changing", false); }
        if (callbacks.HasFlag(PropertyCallbacks.Changed)) { if (changed != null) throw new ArgumentException("Changed supplied twice."); changed = CallbackResolver.Resolve<Action<TOwner, T, T>>(typeof(TOwner), $"On{name}Changed", false); }
        if (callbacks.HasFlag(PropertyCallbacks.Coerce)) { if (coerce != null) throw new ArgumentException("Coerce supplied twice."); coerce = CallbackResolver.Resolve<Func<TOwner, T, T>>(typeof(TOwner), $"On{name}Coerce", false); }
        if (callbacks.HasFlag(PropertyCallbacks.Validate)) { if (validate != null) throw new ArgumentException("Validate supplied twice."); var f = CallbackResolver.Resolve<Func<T, bool>>(typeof(TOwner), $"On{name}Validate", true); validate = value => f(value); }
        if (validate != null && !validate(defaultValue!)) throw new ArgumentException($"Invalid default for {name}.");
        var property = new ObservableProperty<T>(defaultValue,
            changing == null ? null : (o, a, b) => changing((TOwner)o, a, b),
            changed == null ? null : (o, a, b) => changed((TOwner)o, a, b),
            coerce == null ? null : (o, v) => coerce((TOwner)o, v), validate);
        var key = (typeof(TOwner), name);

        lock (RegistrationLock)
        {
            if (ComputedRegistry.ContainsKey(key))
            {
                throw new ArgumentException(
                    $"Property {typeof(TOwner).FullName}.{name} " +
                    "is already registered as a computed property.");
            }

            if (!Registry.TryAdd(key, property))
            {
                throw new ArgumentException(
                    $"Duplicate property {typeof(TOwner).FullName}.{name}.");
            }
        }

        return property;
    }
    internal static string Normalize(string name)
    {
        if (name.EndsWith("Property", StringComparison.Ordinal)) name = name[..^8];
        ArgumentException.ThrowIfNullOrWhiteSpace(name); return name;
    }
    internal static ObservableProperty<T>? Resolve<T>(Type owner, string name)
    {
        for (Type? t = owner; t != null; t = t.BaseType)
        {
            RuntimeHelpers.RunClassConstructor(t.TypeHandle);
            if (!Registry.TryGetValue((t, name), out var p)) continue;
            return p as ObservableProperty<T> ?? throw new InvalidOperationException($"Property {name} registered with a different type.");
        }
        return null;
    }

    private static readonly ConcurrentDictionary<(Type Owner, string Name), ComputedProperty> ComputedRegistry = new();

    private static ConcurrentDictionary<(Type Owner, string Source), string[]> DependencyCache = new();

    public static ComputedProperty RegisterComputed<TOwner>(string[] notifyOn, [CallerMemberName] string name = "")
        where TOwner : SubstrateObject
    {
        name = Normalize(name);

        ArgumentNullException.ThrowIfNull(notifyOn);

        var sources = notifyOn
            .Select(Normalize)
            .Distinct(StringComparer.Ordinal)
            .ToArray();

        if (sources.Contains(name, StringComparer.Ordinal))
        {
            throw new ArgumentException(
                $"{name} cannot depend on itself.");
        }

        var property = new ComputedProperty(
            typeof(TOwner),
            name,
            Array.AsReadOnly(sources));

        var key = (typeof(TOwner), name);

        lock (RegistrationLock)
        {
            if (Registry.ContainsKey(key))
            {
                throw new ArgumentException(
                    $"Property {typeof(TOwner).FullName}.{name} " +
                    "is already registered as a stored property.");
            }

            if (!ComputedRegistry.TryAdd(key, property))
            {
                throw new ArgumentException(
                    $"Duplicate computed property {name}.");
            }

            Volatile.Write(
                ref DependencyCache,
                new ConcurrentDictionary<
                    (Type Owner, string Source), string[]>());
        }

        return property;
    }

    internal static IReadOnlyList<string> ResolveDependencies(
        Type owner,
        string source)
    {
        for (Type? type = owner;
             type != null;
             type = type.BaseType)
        {
            RuntimeHelpers.RunClassConstructor(type.TypeHandle);
        }

        if (ComputedRegistry.IsEmpty)
            return Array.Empty<string>();

        var key = (owner, source);

        var cache = Volatile.Read(ref DependencyCache);

        // Fast path: no registration lock.
        if (cache.TryGetValue(key, out var dependencies))
            return dependencies;

        lock (RegistrationLock)
        {
            // Registration may have replaced the cache.
            cache = Volatile.Read(ref DependencyCache);

            if (cache.TryGetValue(key, out dependencies))
                return dependencies;

            dependencies = BuildDependencies(owner, source);

            cache[key] = dependencies;

            return dependencies;
        }
    }
    private static string[] BuildDependencies(Type owner, string source)
    {
        var graph = new Dictionary<string, HashSet<string>>(
            StringComparer.Ordinal);

        foreach (var entry in ComputedRegistry)
        {
            var property = entry.Value;

            if (!property.OwnerType.IsAssignableFrom(owner))
                continue;

            foreach (var dependency in property.NotifyOn)
            {
                if (!graph.TryGetValue(dependency, out var targets))
                {
                    targets = new HashSet<string>(
                        StringComparer.Ordinal);

                    graph.Add(dependency, targets);
                }

                targets.Add(property.Name);
            }
        }

        var visited = new HashSet<string>(StringComparer.Ordinal);
        var visiting = new HashSet<string>(StringComparer.Ordinal);
        var result = new List<string>();

        void Visit(string name)
        {
            if (visiting.Contains(name))
            {
                throw new InvalidOperationException(
                    $"Circular computed property dependency: {name}");
            }

            if (!visited.Add(name))
                return;

            visiting.Add(name);

            if (graph.TryGetValue(name, out var targets))
            {
                foreach (var target in targets.OrderBy(
                    x => x, StringComparer.Ordinal))
                {
                    Visit(target);
                }
            }

            visiting.Remove(name);

            if (name != source)
                result.Add(name);
        }

        Visit(source);

        result.Reverse();

        return result.ToArray();
    }
}

/// <summary>Small single-threaded observable base, suitable for UI view models.</summary>
public abstract class SubstrateObject : INotifyPropertyChanged
{
    private readonly Dictionary<string, (Type Type, object? Value)> values = new(StringComparer.Ordinal);
    public event PropertyChangedEventHandler? PropertyChanged;
    /// <summary>Reads the stored value or initializes it from registered metadata or the default of T.</summary>
    protected T Get<T>([CallerMemberName] string name = "")
    {
        if (values.TryGetValue(name, out var entry)) return entry.Type == typeof(T) ? (T)entry.Value! : throw new InvalidOperationException($"Type mismatch for {name}.");
        var property = ObservableProperty.Resolve<T>(GetType(), name);
        var value = property == null ? default : property.DefaultValue;
        values.Add(name, (typeof(T), value)); return value!;
    }
    /// <summary>Validates, coerces and stores a changed value, then notifies subscribers. Returns false for an equal value.</summary>
    protected bool Set<T>(T value, [CallerMemberName] string name = "")
        => SetCore(value, name, EqualityComparer<T>.Default);

    private protected bool SetCore<T>(
        T value,
        string name,
        IEqualityComparer<T> comparer)
    {
        var property = ObservableProperty.Resolve<T>(GetType(), name);

        if (property?.Validate != null && !property.Validate(value))
            throw new ArgumentException($"Invalid value for {name}.");

        if (property?.Coerce != null)
            value = property.Coerce(this, value);

        if (property?.Validate != null && !property.Validate(value))
            throw new ArgumentException($"Invalid coerced value for {name}.");

        var old = Get<T>(name);

        if (comparer.Equals(old, value))
            return false;

        // Resolve dependencies before changing the stored value.
        var dependencies = ObservableProperty.ResolveDependencies(
            GetType(), name);

        property?.Changing?.Invoke(this, old, value);

        values[name] = (typeof(T), value);

        property?.Changed?.Invoke(this, old, value);

        RaiseNotifications(name, dependencies);

        return true;
    }

    protected void OnPropertyChanged(
        [CallerMemberName] string name = "")
    {
        var dependencies = ObservableProperty.ResolveDependencies(
            GetType(), name);

        RaiseNotifications(name, dependencies);
    }

    private void RaiseNotifications(
        string name,
        IReadOnlyList<string> dependencies)
    {
        PropertyChanged?.Invoke(
            this, new PropertyChangedEventArgs(name));

        foreach (var dependency in dependencies)
        {
            PropertyChanged?.Invoke(
                this, new PropertyChangedEventArgs(dependency));
        }
    }
}
