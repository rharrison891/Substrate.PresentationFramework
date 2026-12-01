using System.Text.Json;
namespace Substrate.Tools.Generation;
/// <summary>Version-controlled property rules. Expressions and type names are trusted developer input.</summary>
public sealed record PropertyRule(string Name,string Type,string DefaultValue,string? Ancestor=null,string? RequiresProperty=null,
    string Flags="None",string Callbacks="None",string[]? Exclude=null,string? OnlyControl=null)
{
    public bool Applies(ControlDescriptor c) => (Ancestor==null || c.Hierarchy.Contains(Ancestor,StringComparer.Ordinal)) &&
        (RequiresProperty==null || c.Properties.Any(p=>p.Name==RequiresProperty)) &&
        (Exclude==null || !Exclude.Contains(c.FullName,StringComparer.Ordinal)) && (OnlyControl==null || OnlyControl==c.FullName);
}
public sealed class GenerationConfiguration
{
    public int SchemaVersion { get; set; } = 1;
    public string Namespace { get; set; } = "Substrate.PresentationFramework.Controls";
    public string[] ExcludeControls { get; set; } = [];
    public string[]? IncludeControls { get; set; }
    public string[] Events { get; set; } = ["Click","TextChanged","SelectionChanged","Checked","Unchecked","ValueChanged"];
    public string[] ExcludeEvents { get; set; } = [];
    public PropertyRule[] Rules { get; set; } = Defaults();
    public static PropertyRule[] Defaults() => [
        new("CornerRadius","global::System.Windows.CornerRadius","new global::System.Windows.CornerRadius(5)","System.Windows.Controls.Control"),
        new("HoverBackground","global::System.Windows.Media.Brush?","null",RequiresProperty:"Background"),
        new("PressedBackground","global::System.Windows.Media.Brush?","null","System.Windows.Controls.Primitives.ButtonBase"),
        new("HoverForeground","global::System.Windows.Media.Brush?","null",RequiresProperty:"Foreground")];
    public static readonly JsonSerializerOptions Json = new() { WriteIndented=true, PropertyNameCaseInsensitive=true };
    public static GenerationConfiguration Load(string path)
    {
        var config=JsonSerializer.Deserialize<GenerationConfiguration>(File.ReadAllText(path),Json) ?? throw new ArgumentException("Empty configuration.");
        if(config.SchemaVersion!=1) throw new ArgumentException("Unsupported configuration schema."); return config;
    }
}
