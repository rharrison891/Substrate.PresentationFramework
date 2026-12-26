namespace Substrate.Tools.Generation;

/// <summary>Portable discovery model: no Roslyn symbols or reflection objects.</summary>
public sealed record PropertyDescriptor(string Name, string Type, string DeclaringType, bool CanWrite);

/// <summary>Describes a field and whether it is read-only.</summary>
public sealed record FieldDescriptor(string Name, string Type, string DeclaringType, bool IsReadOnlyField);

/// <summary>Identifies a dependency property and the evidence for its read-only status.</summary>
public sealed record DependencyPropertyDescriptor(string Name, string FieldName, string DeclaringType, bool? IsReadOnly, string Evidence);

/// <summary>Describes an event signature and any reason it cannot be exposed as a command.</summary>
public sealed record EventDescriptor(string Name, string DelegateType, string DeclaringType, string[] ParameterTypes, bool Supported, string? Reason);

/// <summary>Captures the signature and accessibility of a discovered method.</summary>
public sealed record MethodDescriptor(string Name, string ReturnType, string[] ParameterTypes, bool IsVirtual, string Accessibility);

/// <summary>Captures constructor arguments and accessibility.</summary>
public sealed record ConstructorDescriptor(string[] ParameterTypes, string Accessibility);

/// <summary>Collects generation eligibility, ancestry and discovered members for a control.</summary>
public sealed record ControlDescriptor(string Name, string FullName, string Namespace, string[] Hierarchy,
    bool Eligible, string? Exclusion, PropertyDescriptor[] Properties, FieldDescriptor[] Fields, EventDescriptor[] Events,
    MethodDescriptor[] Methods, ConstructorDescriptor[] Constructors, DependencyPropertyDescriptor[] DependencyProperties);

/// <summary>Reports a generation issue and whether it prevents output.</summary>
public sealed record Diagnostic(string Code, string Message, bool IsError = true);

/// <summary>Summarizes user declarations that may overlap generated members.</summary>
public sealed record HandwrittenType(string FullName, bool IsPartial, string[] Members, string[] Constructors);

/// <summary>Pairs proposed file contents with an output path relative to the framework root.</summary>
public sealed record GeneratedFile(string RelativePath, string Content);

/// <summary>Collects proposed outputs, diagnostics, selected controls and excluded events.</summary>
public sealed record GenerationPlan(GeneratedFile[] Files, Diagnostic[] Diagnostics, string[] Controls, string[] ExcludedEvents)
{
    /// <summary>Indicates whether the plan contains no errors.</summary>
    public bool Success => Diagnostics.All(d => !d.IsError);
}
