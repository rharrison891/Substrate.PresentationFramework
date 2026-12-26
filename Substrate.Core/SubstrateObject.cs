using System.Collections.Concurrent;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Substrate.Core;

/// <summary>Shared metadata for a stored observable property. Values live in the owning instance.</summary>
/// <typeparam name="T">The type used by the property's getter and setter.</typeparam>
/// <param name="DefaultValue">Initial value. Reference defaults are shared between instances.</param>
/// <param name="Changing">Runs before storage with the owner, old value and effective value.</param>
/// <param name="Changed">Runs after storage and before notification.</param>
/// <param name="Coerce">Transforms a proposed value before equality comparison.</param>
/// <param name="Validate">Tests the default, proposed and coerced values.</param>
public sealed record ObservableProperty<T>(T? DefaultValue, Action<object, T, T>? Changing,
    Action<object, T, T>? Changed, Func<object, T, T>? Coerce, Predicate<T>? Validate);

/// <summary>Owner/name registry. Never stores observable object instances.</summary>
public static partial class ObservableProperty
{
    private static readonly ConcurrentDictionary<(Type Owner, string Name), object> Registry = new();
    private static readonly object RegistrationLock = new();

    /// <summary>Registers shared metadata once on the owner. Keep mutable instance defaults in the owning object.</summary>
    /// <typeparam name="T">Stored value type.</typeparam>
    /// <typeparam name="TOwner">Declaring observable type.</typeparam>
    /// <param name="defaultValue">Initial value on first read.</param>
    /// <param name="changing">Callback before storage.</param>
    /// <param name="changed">Callback after storage.</param>
    /// <param name="coerce">Optional transformation of a proposed value.</param>
    /// <param name="validate">Predicate applied before and after coercion, and to the default.</param>
    /// <param name="callbacks">Convention callbacks to resolve in place of explicit delegates.</param>
    /// <param name="name">Caller name with one terminal Property suffix removed.</param>
    /// <returns>The registered metadata. Derived stored registrations take precedence.</returns>
    /// <exception cref="ArgumentException">Invalid name, callbacks or default, duplicate registration,
    /// or a computed registration of this name on a related owner.</exception>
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
            if (HasComputedConflict(typeof(TOwner), name))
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

    private static string Normalize(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        if (name.EndsWith("Property", StringComparison.Ordinal)) name = name[..^8];
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return name;
    }

    // Run user initializers outside RegistrationLock. Even a matching stored registration
    // on a derived class can have dependants declared on a beforefieldinit base class.
    internal static void InitializeOwners(Type owner)
    {
        for (Type? type = owner; type != null && type != typeof(SubstrateObject); type = type.BaseType)
            RuntimeHelpers.RunClassConstructor(type.TypeHandle);
    }

    internal static ObservableProperty<T>? Resolve<T>(Type owner, string name)
    {
        for (Type? type = owner; type != null && type != typeof(object); type = type.BaseType)
        {
            if (!Registry.TryGetValue((type, name), out var property)) continue;
            return property as ObservableProperty<T>
                ?? throw new InvalidOperationException($"Property {name} registered with a different type.");
        }
        return null;
    }
}

/// <summary>Single-threaded observable storage with shared, thread-safe property registrations.</summary>
public abstract class SubstrateObject : INotifyPropertyChanged
{
    #region Fields

    private readonly Dictionary<string, (Type Type, object? Value)> values = new(StringComparer.Ordinal);
    private PropertyChangedEventHandler? propertyChanged;
    private CollectionObservation? collections;
    private int registrationVersion;

    #endregion

    #region Events

    /// <summary>Raised synchronously for a source followed by each potentially affected computed property.</summary>
    /// <remarks>The first listener starts observation of registered collection sources.
    /// Collection mutations raise only the affected computed names. The last listener's
    /// removal detaches collection handlers.</remarks>
    public event PropertyChangedEventHandler? PropertyChanged
    {
        add
        {
            if (value == null) return;
            // Wait for a listener rather than calling derived getters in a base constructor.
            if (propertyChanged == null || registrationVersion != ObservableProperty.RegistrationVersion)
                ObserveCollections();
            propertyChanged += value;
        }
        remove
        {
            propertyChanged -= value;
            if (propertyChanged == null)
            {
                collections?.Detach();
                collections = null;
            }
        }
    }

    #endregion

    #region Observable Storage

    private ObservableProperty<T>? ResolveProperty<T>(string name)
    {
        // Both paths into storage initialize the whole hierarchy before the first
        // entry. Later writes still look up metadata to observe late registrations.
        var owner = GetType();
        if (values.Count == 0) ObservableProperty.InitializeOwners(owner);
        return ObservableProperty.Resolve<T>(owner, name);
    }

    /// <summary>Reads the stored value or initializes it from registered metadata or the default of T.</summary>
    /// <exception cref="InvalidOperationException">The name was registered or accessed with a different type.</exception>
    protected T Get<T>([CallerMemberName] string name = "")
    {
        if (values.TryGetValue(name, out var entry))
            return entry.Type == typeof(T) ? (T)entry.Value!
                : throw new InvalidOperationException($"Type mismatch for {name}.");

        var property = ResolveProperty<T>(name);
        var value = property == null ? default : property.DefaultValue;
        values.Add(name, (typeof(T), value));
        return value!;
    }

    /// <summary>Validates, coerces and stores a changed value, then notifies subscribers.</summary>
    /// <returns>False for an equal effective value, otherwise true.</returns>
    /// <remarks>Dependencies are resolved before Changing. Exceptions propagate synchronously.
    /// Failure in Changed or a subscriber leaves the write committed and interrupts notification.</remarks>
    /// <exception cref="ArgumentException">The proposed or coerced value failed validation.</exception>
    /// <exception cref="InvalidOperationException">Type mismatch or a reachable dependency cycle.</exception>
    protected bool Set<T>(T value, [CallerMemberName] string name = "")
        => SetCore(value, name, EqualityComparer<T>.Default);

    private protected bool SetCore<T>(T value, string name, IEqualityComparer<T> comparer)
    {
        var property = ResolveProperty<T>(name);

        if (property?.Validate != null && !property.Validate(value))
            throw new ArgumentException($"Invalid value for {name}.");

        if (property?.Coerce != null)
            value = property.Coerce(this, value);

        if (property?.Validate != null && !property.Validate(value))
            throw new ArgumentException($"Invalid coerced value for {name}.");

        var old = Get<T>(name);
        if (comparer.Equals(old, value))
            return false;

        var dependencies = ObservableProperty.ResolveDependencies(GetType(), name);
        property?.Changing?.Invoke(this, old, value);
        values[name] = (typeof(T), value);
        RefreshCollections(name, dependencies);
        property?.Changed?.Invoke(this, old, value);
        RaiseNotifications(name, dependencies);
        return true;
    }

    #endregion

    #region Notifications

    /// <summary>Raises a manual notification and propagates it without writing a value or running callbacks.</summary>
    /// <param name="name">Exact CLR property name. An empty name broadcasts once for all properties.</param>
    /// <remarks>Nested notifications run immediately. Each call uses its own dependency snapshot.
    /// A throwing subscriber interrupts the remaining notifications.</remarks>
    /// <exception cref="InvalidOperationException">A reachable dependency cycle was found before dispatch.</exception>
    protected void OnPropertyChanged([CallerMemberName] string name = "")
    {
        ObservableProperty.InitializeOwners(GetType());
        var dependencies = ObservableProperty.ResolveDependencies(GetType(), name);
        RefreshCollections(name ?? "", dependencies);
        RaiseNotifications(name, dependencies);
    }

    private void ObserveCollections()
    {
        var sources = ObservableProperty.ResolveCollectionSources(GetType(), out int version);
        if (collections != null)
            collections.UpdateSources(sources);
        else if (sources.Length != 0)
            collections = new CollectionObservation(this, sources);
        registrationVersion = version;
    }

    private void RefreshCollections(string? name, string[] dependencies)
    {
        if (propertyChanged == null) return;
        if (registrationVersion != ObservableProperty.RegistrationVersion)
            ObserveCollections();
        collections?.Refresh(name, dependencies);
    }

    internal void NotifyCollectionDependants(string[] dependencies)
    {
        RefreshCollections(null, dependencies);
        RaiseDependants(dependencies);
    }

    private void RaiseNotifications(string? name, string[] dependencies)
    {
        propertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        RaiseDependants(dependencies);
    }

    private void RaiseDependants(string[] dependencies)
    {
        foreach (var dependency in dependencies)
            propertyChanged?.Invoke(this, new PropertyChangedEventArgs(dependency));
    }

    #endregion
}
