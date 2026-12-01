namespace Substrate.Tools.Generation;
/// <summary>Portable discovery model: no Roslyn symbols or reflection objects.</summary>
public sealed record PropertyDescriptor(string Name,string Type,string DeclaringType,bool CanWrite);
public sealed record FieldDescriptor(string Name,string Type,string DeclaringType,bool IsReadOnlyField);
public sealed record DependencyPropertyDescriptor(string Name,string FieldName,string DeclaringType,bool? IsReadOnly,string Evidence);
public sealed record EventDescriptor(string Name,string DelegateType,string DeclaringType,string[] ParameterTypes,bool Supported,string? Reason);
public sealed record MethodDescriptor(string Name,string ReturnType,string[] ParameterTypes,bool IsVirtual,string Accessibility);
public sealed record ConstructorDescriptor(string[] ParameterTypes,string Accessibility);
public sealed record ControlDescriptor(string Name,string FullName,string Namespace,string[] Hierarchy,
    bool Eligible,string? Exclusion,PropertyDescriptor[] Properties,FieldDescriptor[] Fields,EventDescriptor[] Events,
    MethodDescriptor[] Methods,ConstructorDescriptor[] Constructors,DependencyPropertyDescriptor[] DependencyProperties);
public sealed record Diagnostic(string Code,string Message,bool IsError=true);
public sealed record HandwrittenType(string FullName,bool IsPartial,string[] Members,string[] Constructors);
public sealed record GeneratedFile(string RelativePath,string Content);
public sealed record GenerationPlan(GeneratedFile[] Files,Diagnostic[] Diagnostics,string[] Controls,string[] ExcludedEvents)
{
    public bool Success => Diagnostics.All(d => !d.IsError);
}
