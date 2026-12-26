using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Substrate.Core;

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
            if (value == null)
                return;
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
        if (values.Count == 0)
            ObservableProperty.InitializeOwners(owner);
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
        if (propertyChanged == null)
            return;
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
