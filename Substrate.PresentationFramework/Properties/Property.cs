using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Windows;
using Substrate.Core;

namespace Substrate.PresentationFramework.Properties;

/// <summary>Owner/name lookup of native WPF identifiers. WPF exclusively owns value storage.</summary>
public static class Property
{
    private static readonly ConcurrentDictionary<(Type Owner, string Name), DependencyProperty> Registry = new();

    /// <summary>Registers a native dependency property, normally from a static field named after the property with a Property suffix.</summary>
    public static DependencyProperty Register<T, TOwner>(T? defaultValue = default,
        Action<TOwner, T, T>? changed = null, Func<TOwner, T, T>? coerce = null, Predicate<T>? validate = null,
        FrameworkPropertyMetadataOptions flags = FrameworkPropertyMetadataOptions.None,
        PropertyCallbacks callbacks = PropertyCallbacks.None, [CallerMemberName] string name = "") where TOwner : DependencyObject
        => RegisterCore(defaultValue, changed, coerce, validate, flags, callbacks, name, false).Property;

    /// <summary>The owning class must keep the returned key private; publish only its DependencyProperty.</summary>
    public static DependencyPropertyKey RegisterReadOnly<T, TOwner>(T? defaultValue = default,
        Action<TOwner, T, T>? changed = null, Func<TOwner, T, T>? coerce = null, Predicate<T>? validate = null,
        FrameworkPropertyMetadataOptions flags = FrameworkPropertyMetadataOptions.None,
        PropertyCallbacks callbacks = PropertyCallbacks.None, [CallerMemberName] string name = "") where TOwner : DependencyObject
        => RegisterCore(defaultValue, changed, coerce, validate, flags, callbacks, name, true).Key!;

    private static (DependencyProperty Property, DependencyPropertyKey? Key) RegisterCore<T, TOwner>(T? value,
        Action<TOwner, T, T>? changed, Func<TOwner, T, T>? coerce, Predicate<T>? validate,
        FrameworkPropertyMetadataOptions flags, PropertyCallbacks callbacks, string name, bool readOnly) where TOwner : DependencyObject
    {
        if (name.EndsWith("PropertyKey", StringComparison.Ordinal))
            name = name[..^11];
        else if (name.EndsWith("Property", StringComparison.Ordinal))
            name = name[..^8];
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        CallbackResolver.Check(callbacks, true);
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
            validate = v => f(v);
        }
        PropertyChangedCallback? onChanged = changed == null ? null : (o, e) => changed((TOwner)o, (T)e.OldValue, (T)e.NewValue);
        CoerceValueCallback? onCoerce = coerce == null ? null : (o, v) => coerce((TOwner)o, (T)v);
        ValidateValueCallback? onValidate = validate == null ? null : v => validate((T)v);
        var metadata = new FrameworkPropertyMetadata(value, flags, onChanged, onCoerce);
        var key = readOnly ? DependencyProperty.RegisterReadOnly(name, typeof(T), typeof(TOwner), metadata, onValidate) : null;
        var dp = key?.DependencyProperty ?? DependencyProperty.Register(name, typeof(T), typeof(TOwner), metadata, onValidate);
        if (!Registry.TryAdd((typeof(TOwner), name), dp))
            throw new InvalidOperationException($"Duplicate {typeof(TOwner).FullName}.{name}.");
        return (dp, key);
    }

    /// <summary>Finds a helper-registered identifier on this owner or its base types.</summary>
    public static DependencyProperty Resolve(Type ownerType, string name)
    {
        for (Type? t = ownerType; t != null; t = t.BaseType)
        {
            RuntimeHelpers.RunClassConstructor(t.TypeHandle);
            if (Registry.TryGetValue((t, name), out var p))
                return p;
        }
        throw new InvalidOperationException($"Property '{name}' was not registered for '{ownerType.FullName}'.");
    }

    /// <summary>Reads the effective WPF value for the named property.</summary>
    public static T Get<T>(DependencyObject owner, [CallerMemberName] string name = "") => (T)owner.GetValue(Resolve(owner.GetType(), name));

    /// <summary>Sets a local value for the named property.</summary>
    public static void Set<T>(DependencyObject owner, T value, [CallerMemberName] string name = "") => owner.SetValue(Resolve(owner.GetType(), name), value);

    /// <summary>Changes the current value while preserving its existing source, including bindings.</summary>
    public static void SetCurrent<T>(DependencyObject owner, T value, [CallerMemberName] string name = "") => owner.SetCurrentValue(Resolve(owner.GetType(), name), value);

    /// <summary>Removes the local value so WPF can resolve the next applicable value.</summary>
    public static void Clear(DependencyObject owner, [CallerMemberName] string name = "") => owner.ClearValue(Resolve(owner.GetType(), name));
}
