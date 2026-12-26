using System.Text.Json;

namespace Substrate.Tools.Generation;

/// <summary>Version-controlled property rules. Expressions and type names are trusted developer input.</summary>
public sealed record PropertyRule(string Name, string Type, string DefaultValue, string? Ancestor = null, string? RequiresProperty = null,
    string Flags = "None", string Callbacks = "None", string[]? Exclude = null, string? OnlyControl = null)
{
    /// <summary>Checks the control hierarchy, required property and inclusion constraints.</summary>
    public bool Applies(ControlDescriptor c) => (Ancestor == null || c.Hierarchy.Contains(Ancestor, StringComparer.Ordinal)) &&
        (RequiresProperty == null || c.Properties.Any(p => p.Name == RequiresProperty)) &&
        (Exclude == null || !Exclude.Contains(c.FullName, StringComparer.Ordinal)) && (OnlyControl == null || OnlyControl == c.FullName);
}

/// <summary>Defines which WPF controls, events and additional properties are generated.</summary>
public sealed class GenerationConfiguration
{
    /// <summary>Gets or sets the configuration format version.</summary>
    public int SchemaVersion { get; set; } = 1;

    /// <summary>Gets or sets the namespace for generated controls.</summary>
    public string Namespace { get; set; } = "Substrate.PresentationFramework.Controls";

    /// <summary>Lists native control names to omit.</summary>
    public string[] ExcludeControls { get; set; } = [];

    /// <summary>Restricts generation to these control names when supplied.</summary>
    public string[]? IncludeControls
    {
        get; set;
    }

    /// <summary>Lists events eligible for command generation.</summary>
    public string[] Events { get; set; } = ["Click", "TextChanged", "SelectionChanged", "Checked", "Unchecked", "ValueChanged"];

    /// <summary>Lists events excluded from command generation.</summary>
    public string[] ExcludeEvents { get; set; } = [];

    /// <summary>Gets or sets the property rules evaluated for each control.</summary>
    public PropertyRule[] Rules { get; set; } = Defaults();

    /// <summary>Creates a fresh set of built-in appearance rules.</summary>
    public static PropertyRule[] Defaults() => [
        new("CornerRadius","global::System.Windows.CornerRadius","new global::System.Windows.CornerRadius(5)","System.Windows.Controls.Control"),
        new("HoverBackground","global::System.Windows.Media.Brush?","null",RequiresProperty:"Background"),
        new("PressedBackground","global::System.Windows.Media.Brush?","null","System.Windows.Controls.Primitives.ButtonBase"),
        new("HoverForeground","global::System.Windows.Media.Brush?","null",RequiresProperty:"Foreground")];

    /// <summary>Provides the JSON settings used to read and write configuration files.</summary>
    public static readonly JsonSerializerOptions Json = new() { WriteIndented = true, PropertyNameCaseInsensitive = true };

    /// <summary>Reads a configuration file and rejects unsupported schema versions.</summary>
    public static GenerationConfiguration Load(string path)
    {
        var config = JsonSerializer.Deserialize<GenerationConfiguration>(File.ReadAllText(path), Json) ?? throw new ArgumentException("Empty configuration.");
        if (config.SchemaVersion != 1)
            throw new ArgumentException("Unsupported configuration schema.");
        return config;
    }
}
