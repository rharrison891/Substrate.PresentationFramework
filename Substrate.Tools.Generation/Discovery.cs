using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Substrate.Tools.Generation;

/// <summary>Metadata-only WPF inspection using Roslyn. Safe to run on non-Windows hosts.</summary>
public sealed class Discovery
{
    internal static string TypeName(ITypeSymbol t) => t.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);

    /// <summary>Inspects the reference assemblies and describes available controls and their members.</summary>
    public ControlDescriptor[] Discover(string[] references)
    {
        var compilation = CSharpCompilation.Create("Discovery", references: ReferenceCatalog.Metadata(references));
        var assemblies = compilation.References.Select(compilation.GetAssemblyOrModuleSymbol).OfType<IAssemblySymbol>()
            .Where(a => a.Name is "PresentationFramework" or "PresentationCore" or "WindowsBase");
        return assemblies.SelectMany(a => Types(a.GlobalNamespace)).Where(t => t.DeclaredAccessibility == Accessibility.Public && Hierarchy(t).Any(b => b.ToDisplayString() == "System.Windows.DependencyObject"))
            .Select(Describe).OrderBy(t => t.FullName, StringComparer.Ordinal).ToArray();
    }

    private static IEnumerable<INamedTypeSymbol> Types(INamespaceSymbol ns)
    {
        foreach (var t in ns.GetTypeMembers())
            yield return t;
        foreach (var child in ns.GetNamespaceMembers())
        foreach (var t in Types(child))
            yield return t;
    }

    private static IEnumerable<INamedTypeSymbol> Hierarchy(INamedTypeSymbol t)
    {
        for (var b = t; b != null; b = b.BaseType)
            yield return b;
    }

    private static ControlDescriptor Describe(INamedTypeSymbol t)
    {
        var chain = Hierarchy(t).ToArray();
        bool control = chain.Any(x => x.ToDisplayString() is "System.Windows.Controls.Control" or "System.Windows.Window");
        string? reason = !control ? "Outside initial Control/Window scope." : t.IsSealed ? "Sealed type." : t.IsAbstract ? "Abstract type." : t.IsGenericType ? "Generic type." :
            !t.InstanceConstructors.Any(c => c.Parameters.Length == 0 && c.DeclaredAccessibility is Accessibility.Public or Accessibility.Protected or Accessibility.ProtectedOrInternal) ? "No accessible parameterless constructor." : null;
        var members = chain.SelectMany(b => b.GetMembers()).ToArray();
        bool Accessible(ISymbol s) => s.DeclaredAccessibility is Accessibility.Public or Accessibility.Protected or Accessibility.ProtectedOrInternal;
        var props = members.OfType<IPropertySymbol>().Where(p => Accessible(p) && !p.IsIndexer && !p.IsStatic).GroupBy(p => p.Name).Select(g => g.First())
            .Select(p => new PropertyDescriptor(p.Name, TypeName(p.Type), p.ContainingType.ToDisplayString(), p.SetMethod != null && Accessible(p.SetMethod))).OrderBy(p => p.Name, StringComparer.Ordinal).ToArray();
        var fields = members.OfType<IFieldSymbol>().Where(Accessible).GroupBy(f => f.Name).Select(g => g.First()).Select(f => new FieldDescriptor(f.Name, TypeName(f.Type), f.ContainingType.ToDisplayString(), f.IsReadOnly)).OrderBy(f => f.Name, StringComparer.Ordinal).ToArray();
        var events = members.OfType<IEventSymbol>().Where(e => e.DeclaredAccessibility == Accessibility.Public && !e.IsStatic).GroupBy(e => e.Name).Select(g => g.First()).Select(e =>
        {
            var invoke = (e.Type as INamedTypeSymbol)?.DelegateInvokeMethod;
            var supported = invoke != null && invoke.ReturnsVoid && invoke.Parameters.Length == 2 && invoke.Parameters.All(p => p.RefKind == RefKind.None) &&
                invoke.Parameters[0].Type.SpecialType == SpecialType.System_Object && EventArgs(invoke.Parameters[1].Type);
            return new EventDescriptor(e.Name, TypeName(e.Type), e.ContainingType.ToDisplayString(), invoke?.Parameters.Select(p => TypeName(p.Type)).ToArray() ?? [], supported, supported ? null : "Requires void(object, EventArgs-derived) with no ref/out parameters.");
        }).OrderBy(e => e.Name, StringComparer.Ordinal).ToArray();
        var methods = members.OfType<IMethodSymbol>().Where(m => Accessible(m) && m.MethodKind == MethodKind.Ordinary).Select(m => new MethodDescriptor(m.Name, TypeName(m.ReturnType), m.Parameters.Select(p => TypeName(p.Type)).ToArray(), m.IsVirtual || m.IsOverride, m.DeclaredAccessibility.ToString())).ToArray();
        var ctors = t.InstanceConstructors.Where(Accessible).Select(c => new ConstructorDescriptor(c.Parameters.Select(p => TypeName(p.Type)).ToArray(), c.DeclaredAccessibility.ToString())).ToArray();
        var dependencyProperties = fields.Where(f => f.Type == "global::System.Windows.DependencyProperty").Select(f =>
        {
            var propertyName = f.Name.EndsWith("Property", StringComparison.Ordinal) ? f.Name[..^8] : f.Name;
            var key = members.OfType<IFieldSymbol>().Any(m => m.Type.ToDisplayString() == "System.Windows.DependencyPropertyKey" && m.Name == propertyName + "PropertyKey");
            // An absent CLR setter is evidence only; registration may still be writable through SetValue.
            return new DependencyPropertyDescriptor(propertyName, f.Name, f.DeclaringType, key ? true : null, key ? "Native DependencyPropertyKey field found." : "Runtime metadata needed; CLR setter absence is not proof of a read-only dependency property.");
        }).ToArray();
        return new(t.Name, t.ToDisplayString(), t.ContainingNamespace.ToDisplayString(), chain.Select(b => b.ToDisplayString()).ToArray(), reason == null, reason, props, fields, events, methods, ctors, dependencyProperties);
    }

    private static bool EventArgs(ITypeSymbol t)
    {
        for (var b = t as INamedTypeSymbol; b != null; b = b.BaseType)
        if (b.ToDisplayString() == "System.EventArgs")
            return true;
        return false;
    }
}
