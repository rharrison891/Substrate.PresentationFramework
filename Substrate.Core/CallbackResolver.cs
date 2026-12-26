using System.Linq.Expressions;
using System.Reflection;

namespace Substrate.Core;

/// <summary>Compiles convention callbacks once; no reflection in value access or invocation.</summary>
public static class CallbackResolver
{
    /// <summary>Compiles the single declared method matching the delegate signature. Instance delegates take the receiver first.</summary>
    public static TDelegate Resolve<TDelegate>(Type owner, string name, bool isStatic) where TDelegate : Delegate
    {
        var invoke = typeof(TDelegate).GetMethod("Invoke")!;
        var parameters = invoke.GetParameters().Select(p => Expression.Parameter(p.ParameterType, p.Name)).ToArray();
        var arguments = isStatic ? parameters : parameters.Skip(1).ToArray();
        var methods = owner.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly | (isStatic ? BindingFlags.Static : BindingFlags.Instance))
            .Where(m => m.Name == name && !m.IsGenericMethod && m.ReturnType == invoke.ReturnType &&
                m.GetParameters().Select(p => p.ParameterType).SequenceEqual(arguments.Select(p => p.Type))).ToArray();
        if (methods.Length != 1)
            throw new ArgumentException($"Callback {owner.FullName}.{name} must be {(isStatic ? "static" : "instance")} {invoke.ReturnType.Name} ({string.Join(", ", arguments.Select(p => p.Type.Name))}). Found {methods.Length} exact matches.");
        return Expression.Lambda<TDelegate>(Expression.Call(isStatic ? null : parameters[0], methods[0], arguments), parameters).Compile();
    }

    /// <summary>Rejects unknown flags and pre-change callbacks on WPF dependency properties.</summary>
    public static void Check(PropertyCallbacks callbacks, bool dependencyProperty = false)
    {
        const PropertyCallbacks all = PropertyCallbacks.Changing | PropertyCallbacks.Changed | PropertyCallbacks.Coerce | PropertyCallbacks.Validate;
        if ((callbacks & ~all) != 0 || (dependencyProperty && callbacks.HasFlag(PropertyCallbacks.Changing)))
            throw new ArgumentException("Unknown callback flags, or Changing requested for a WPF dependency property. WPF provides no pre-change callback.", nameof(callbacks));
    }
}
