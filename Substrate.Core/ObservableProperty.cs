using System.Collections.Concurrent;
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
        name = Normalize(name);
        CallbackResolver.Check(callbacks);
        if (callbacks.HasFlag(PropertyCallbacks.Changing))
        {
            if (changing != null)
                throw new ArgumentException("Changing supplied twice.");
            changing = CallbackResolver.Resolve<Action<TOwner, T, T>>(typeof(TOwner), $"On{name}Changing", false);
        }
        if (callbacks.HasFlag(PropertyCallbacks.Changed))
        {
            if (changed != null)
                throw new ArgumentException("Changed supplied twice.");
            changed = CallbackResolver.Resolve<Action<TOwner, T, T>>(typeof(TOwner), $"On{name}Changed", false);
        }
        if (callbacks.HasFlag(PropertyCallbacks.Coerce))
        {
            if (coerce != null)
                throw new ArgumentException("Coerce supplied twice.");
            coerce = CallbackResolver.Resolve<Func<TOwner, T, T>>(typeof(TOwner), $"On{name}Coerce", false);
        }
        if (callbacks.HasFlag(PropertyCallbacks.Validate))
        {
            if (validate != null)
                throw new ArgumentException("Validate supplied twice.");
            var f = CallbackResolver.Resolve<Func<T, bool>>(typeof(TOwner), $"On{name}Validate", true);
            validate = value => f(value);
        }
        if (validate != null && !validate(defaultValue!))
            throw new ArgumentException($"Invalid default for {name}.");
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
        if (name.EndsWith("Property", StringComparison.Ordinal))
            name = name[..^8];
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
            if (!Registry.TryGetValue((type, name), out var property))
                continue;
            return property as ObservableProperty<T>
                ?? throw new InvalidOperationException($"Property {name} registered with a different type.");
        }
        return null;
    }
}
