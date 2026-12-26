using System.ComponentModel;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using Substrate.DeveloperTools.Controls;

namespace Substrate.DeveloperTools.Models;

internal sealed record BindingRow(string Key, string View, string Context, string Source,
    string Path, string SourceValue, string Target, string TargetValue, string Status,
    bool Problem, string Details);

internal sealed class BindingInspection
{
    private const string Unknown = "Unavailable";
    private sealed record Identity(int Number);
    private readonly ConditionalWeakTable<object, Identity> identities = new();
    private int next;
    private readonly List<(WeakReference<DependencyObject> Target, DependencyProperty Property)> slots = [];

    private string Label(object? value)
    {
        if (value is null || value == DependencyProperty.UnsetValue)
            return Unknown;
        var name = value is FrameworkElement element && element.CheckAccess() && element.Name.Length > 0
            ? $" ({element.Name})" : "";
        return $"{value.GetType().Name}{name} #{identities.GetValue(value, _ => new(++next)).Number}";
    }

    public void Clear() => slots.Clear();

    public void Discover(DependencyObject root)
    {
        root.VerifyAccess();
        var templateProperties = new Dictionary<Type, DependencyProperty[]>();
        var pending = new Stack<DependencyObject>();
        pending.Push(root);
        while (pending.TryPop(out var node))
        {
            if (node is DeveloperConsole or BindingView)
                continue;
            var values = node.GetLocalValueEnumerator();
            while (values.MoveNext())
            {
                var property = values.Current.Property;
                if (BindingOperations.IsDataBound(node, property))
                    slots.Add((new(node), property));
            }
            // A DataTemplate can supply expressions without a local value on its children.
            if (node is FrameworkElement { TemplatedParent: not null })
            {
                var type = node.GetType();
                if (!templateProperties.TryGetValue(type, out var properties))
                {
                    properties = type.GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy)
                        .Where(f => f.FieldType == typeof(DependencyProperty) && f.IsInitOnly)
                        .Select(f => f.GetValue(null)).OfType<DependencyProperty>().Distinct().ToArray();
                    templateProperties.Add(type, properties);
                }
                foreach (var property in properties)
                    if (DependencyPropertyHelper.GetValueSource(node, property) is { IsExpression: true, BaseValueSource: not BaseValueSource.Local } &&
                        BindingOperations.IsDataBound(node, property))
                        slots.Add((new(node), property));
            }
            if (node is not (Visual or Visual3D))
                continue;
            for (int i = VisualTreeHelper.GetChildrenCount(node) - 1; i >= 0; i--)
                pending.Push(VisualTreeHelper.GetChild(node, i));
        }
    }

    public List<BindingRow> Read()
    {
        var rows = new List<BindingRow>();
        foreach (var (weak, property) in slots)
        {
            if (!weak.TryGetTarget(out var target) || PresentationSource.FromDependencyObject(target) is null)
                continue;
            var expression = BindingOperations.GetBindingExpressionBase(target, property);
            if (expression is null)
                continue;
            if (Window.GetWindow(target) is not { IsVisible: true } window)
                continue;
            var view = Label(window);
            var context = Label((target as FrameworkElement)?.DataContext);
            var destination = $"{Label(target)}.{property.Name}";
            var value = Format(target.GetValue(property));
            Append(expression, "root");

            void Append(BindingExpressionBase current, string index)
            {
                var single = current as BindingExpression;
                var binding = single?.ParentBinding;
                var source = single?.DataItem;
                var owner = single?.ResolvedSource;
                var member = single?.ResolvedSourcePropertyName;
                var path = binding?.Path?.Path ?? binding?.XPath ?? (single == null
                    ? current.ParentBindingBase.GetType().Name : "(object)");
                var multiBinding = (current as MultiBindingExpression)?.ParentMultiBinding;
                var converter = binding?.Converter?.GetType().FullName
                    ?? multiBinding?.Converter?.GetType().FullName;
                var error = current.ValidationError;
                var status = current.Status.ToString();
                if (error != null)
                    status += " / validation";
                var (type, sourceValue) = InspectMember(owner, member);
                var sourceLabel = Label(source);
                var origin = binding?.ElementName is string name ? $"ElementName {name}"
                    : binding?.RelativeSource?.Mode.ToString() ?? "Data item";
                var details = $"""
                    {index}   {current.ParentBindingBase.GetType().Name}   {status}
                    Window: {view}    DataContext: {context}
                    {origin}: {sourceLabel} ({source?.GetType().FullName ?? Unknown})    Path: {path}
                    Resolved owner: {Label(owner)}    Member: {member ?? Unknown} ({type})
                    Source storage: {sourceValue}
                    Final target: {destination} ({property.PropertyType.FullName}) = {value}
                    Declared mode: {binding?.Mode.ToString() ?? multiBinding?.Mode.ToString() ?? Unknown}    Update: {binding?.UpdateSourceTrigger.ToString() ?? multiBinding?.UpdateSourceTrigger.ToString() ?? Unknown}
                    Converter: {converter ?? "None reported"}    Ownership: {Unknown}
                    Error: {(error != null ? Format(error.ErrorContent) : current.HasError ? status : "None reported")}
                    """;
                rows.Add(new($"{destination}/{property.OwnerType.FullName}/{index}", view, context,
                    sourceLabel, index == "root" ? path : $"{index} {path}", sourceValue, destination, value,
                    status, current.HasError || current.Status is BindingStatus.PathError or BindingStatus.UpdateTargetError or BindingStatus.UpdateSourceError, details));
                var children = current switch
                {
                    MultiBindingExpression multi => multi.BindingExpressions,
                    PriorityBindingExpression priority => priority.BindingExpressions,
                    _ => null
                };
                if (children != null)
                    for (int i = 0; i < children.Count; i++)
                        Append(children[i], $"{index}[{i}]");
            }
        }
        return rows;
    }

    // Never re-evaluate a property path, call an application getter or format arbitrary objects.
    private static (string Type, string Value) InspectMember(object? owner, string? member)
    {
        if (owner == null || string.IsNullOrEmpty(member) ||
            owner is System.Windows.Threading.DispatcherObject dispatcher && !dispatcher.CheckAccess())
            return (Unknown, Unknown);
        if (owner is DependencyObject dependencyObject &&
            DependencyPropertyDescriptor.FromName(member, owner.GetType(), owner.GetType()) is { } descriptor)
        {
            var dp = descriptor.DependencyProperty;
            return (dp.PropertyType.FullName ?? Unknown, Format(dependencyObject.GetValue(dp)));
        }
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly;
        for (var type = owner.GetType(); type != null; type = type.BaseType)
        {
            PropertyInfo? property;
            try
            { property = type.GetProperty(member, flags); }
            catch (AmbiguousMatchException) { return (Unknown, Unknown); }
            if (property == null)
                continue;
            var field = type.GetField($"<{member}>k__BackingField", flags | BindingFlags.NonPublic);
            var value = field != null && field.IsDefined(typeof(CompilerGeneratedAttribute), false)
                ? Format(field.GetValue(owner)) : Unknown;
            return (property.PropertyType.FullName ?? Unknown, value);
        }
        return (Unknown, Unknown);
    }

    private static string Format(object? value) => value switch
    {
        null => "(null)",
        string s => s.Length > 256 ? s[..256] + "..." : s,
        bool or byte or sbyte or short or ushort or int or uint or long or ulong or float or double
            or decimal or char or DateTime or Guid or Enum => value.ToString() ?? Unknown,
        _ => $"[{value.GetType().Name}]"
    };
}
