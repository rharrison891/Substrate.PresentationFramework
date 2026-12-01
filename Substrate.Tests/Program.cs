using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Xml.Linq;
using Substrate.Core;
using Substrate.Tools.Generation;
var root=Path.GetFullPath(args.FirstOrDefault() ?? ".");
var results=new List<(string,bool)>();
void Test(string name,Action action) { try { action(); results.Add((name,true)); System.Console.WriteLine("PASS "+name); } catch(Exception e) { results.Add((name,false)); System.Console.WriteLine("FAIL "+name+": "+e); } }
void Assert(bool value,string message="Assertion failed") { if(!value) throw new Exception(message); }
Test("Observable defaults, equality, notifications, isolation and callbacks",()=>{
    var a=new Person(); var b=new Person(); var notifications=0; a.PropertyChanged+=(_,_)=>notifications++;
    Assert(a.Age==4 && b.Age==4); a.Age=7; Assert(a.Age==7 && b.Age==4 && notifications==1);
    a.Age=7; Assert(notifications==1); a.Age=200; Assert(a.Age==120 && a.Trace.SequenceEqual(new[]{"changing","changed","changing","changed"}));
    try { a.Age=-1; throw new Exception("Validation was ignored"); } catch(ArgumentException) { }
    Assert(a.Age==120);
});
Test("Observable unregistered lazy values and inheritance",()=>{
    var p=new ChildPerson(); Assert(p.Name==null); p.Name="Rich"; Assert(p.Name=="Rich" && p.Age==4);
});
Test("Callback signature diagnostics",()=>{
    try { ObservableProperty.Register<int,Person>(callbacks:PropertyCallbacks.Changed,name:"Missing"); throw new Exception("Missing callback accepted"); } catch(ArgumentException ex) { Assert(ex.Message.Contains("OnMissingChanged")); }
    try { CallbackResolver.Check(PropertyCallbacks.Changing,true); throw new Exception("WPF Changing accepted"); } catch(ArgumentException) { }
});
Test("Observable instances are collectible",()=>{
    var weak=MakeWeak(); for(var i=0;i<5 && weak.IsAlive;i++) { GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect(); }
    Assert(!weak.IsAlive,"Static registry retains instance");
});
var refs=ReferenceCatalog.Find(); var controls=new Discovery().Discover(refs);
Test("Roslyn inherited discovery and exclusions",()=>{
    var box=controls.Single(c=>c.FullName=="System.Windows.Controls.TextBox"); Assert(box.Eligible);
    Assert(box.Properties.Any(p=>p.Name=="Foreground") && box.Events.Any(e=>e.Name=="TextChanged"));
    Assert(box.Fields.Any(f=>f.Name=="TextProperty") && box.Methods.Any(m=>m.IsVirtual));
    Assert(controls.Any(c=>!c.Eligible && c.Exclusion!.Contains("Abstract")));
});
var framework=Path.Combine(root,"Substrate.PresentationFramework");
var handwritten=SourceAnalysis.Analyse(framework,refs);
var config=GenerationConfiguration.Load(Path.Combine(root,"generation.json"));
var plan=new GenerationEngine().Plan(controls,config,handwritten);
Test("Generated C# compiles independently of the tool",()=>{
    var ds=Validation.CSharp(plan,framework,Path.Combine(root,"Substrate.Core"),refs);
    Assert(plan.Success && ds.All(d=>!d.IsError),string.Join("\n",plan.Diagnostics.Concat(ds).Where(d=>d.IsError)));
});
Test("Generation is deterministic and matches checked-in outputs",()=>{
    var again=new GenerationEngine().Plan(controls,config,handwritten);
    Assert(plan.Files.SequenceEqual(again.Files));
    foreach(var f in plan.Files) Assert(File.ReadAllText(Path.Combine(framework,f.RelativePath))==f.Content,"Stale generated output: "+f.RelativePath);
});
Test("HoverForeground rule requires no engine changes",()=>{
    var noHover=GenerationConfiguration.Load(Path.Combine(root,"generation.json")); noHover.Rules=noHover.Rules.Where(r=>r.Name!="HoverForeground").ToArray();
    var before=new GenerationEngine().Plan(controls,noHover,handwritten);
    Assert(!before.Files[0].Content.Contains(" HoverForeground ") && plan.Files[0].Content.Contains(" HoverForeground "));
});
Test("Handwritten member and generated collision handling",()=>{
    var manual=new HandwrittenType(config.Namespace+".SubstrateButton",true,["HoverForeground"],[]);
    var p=new GenerationEngine().Plan(controls,config,[manual]);
    Assert(p.Diagnostics.Any(d=>d.Code=="SG100" && d.Message.Contains("HoverForeground")));
    var invalid=GenerationConfiguration.Load(Path.Combine(root,"generation.json")); invalid.Rules=[..invalid.Rules,invalid.Rules[0]];
    Assert(!new GenerationEngine().Plan(controls,invalid,[]).Success);
});
Test("Safe regeneration preserves handwritten files and refuses unowned output",()=>{
    var temp=Path.Combine(Path.GetTempPath(),"substrate-tests-"+Guid.NewGuid().ToString("N")); Directory.CreateDirectory(temp);
    try {
        File.WriteAllText(Path.Combine(temp,"Manual.cs"),"keep"); OutputWriter.Write(plan,temp);
        OutputWriter.Write(plan,temp); Assert(File.ReadAllText(Path.Combine(temp,"Manual.cs"))=="keep");
        var source=File.ReadAllText(Path.Combine(temp,GenerationEngine.ControlsPath));
        File.WriteAllText(Path.Combine(temp,GenerationEngine.StylesPath),"handwritten");
        try { OutputWriter.Write(plan,temp); throw new Exception("Overwrote unowned file"); } catch(InvalidOperationException) { }
        Assert(File.ReadAllText(Path.Combine(temp,GenerationEngine.ControlsPath))==source);
        Assert(File.ReadAllText(Path.Combine(temp,GenerationEngine.StylesPath))=="handwritten");
        var invalid=plan with { Diagnostics=[new("TEST","invalid")] };
        try { OutputWriter.Write(invalid,temp); throw new Exception("Invalid plan committed"); } catch(InvalidOperationException) { }
    } finally { Directory.Delete(temp,true); }
});
Test("Handwritten discovery excludes generated headers and directories",()=>{
    var temp=Path.Combine(Path.GetTempPath(),"substrate-source-"+Guid.NewGuid().ToString("N")); Directory.CreateDirectory(Path.Combine(temp,"Generated"));
    try {
        File.WriteAllText(Path.Combine(temp,"Manual.cs"),"namespace Fixture; public partial class Example { private int field; public int Name { get; set; } public void OnChanged() {} public Example() {} }");
        File.WriteAllText(Path.Combine(temp,"Generated","Old.cs"),"namespace Fixture; public partial class Ignored {} ");
        File.WriteAllText(Path.Combine(temp,"Old.cs"),GenerationEngine.Header+"\nnamespace Fixture; public partial class AlsoIgnored {} ");
        var types=SourceAnalysis.Analyse(temp,refs); Assert(types.Length==1 && types[0].IsPartial && types[0].Constructors.Length==1);
        Assert(types[0].Members.Order().SequenceEqual(new[]{"Name","OnChanged","field"}.Order()));
    } finally { Directory.Delete(temp,true); }
});
Test("Explicit control rule overrides broad rules",()=>{
    var overrideConfig=GenerationConfiguration.Load(Path.Combine(root,"generation.json"));
    overrideConfig.Rules=[..overrideConfig.Rules,new PropertyRule("CornerRadius","global::System.Windows.CornerRadius","new global::System.Windows.CornerRadius(12)",OnlyControl:"System.Windows.Controls.Button")];
    var proposed=new GenerationEngine().Plan(controls,overrideConfig,[]); Assert(proposed.Success);
    Assert(proposed.Files[0].Content.Contains("CornerRadius(12)"));
});
Test("Callback signature and malformed C# validation preserve existing output",()=>{
    var temp=Path.Combine(Path.GetTempPath(),"substrate-validation-"+Guid.NewGuid().ToString("N")); Directory.CreateDirectory(temp);
    try {
        File.WriteAllText(Path.Combine(temp,"Callbacks.cs"),"namespace Substrate.PresentationFramework.Controls; public partial class SubstrateButton { private int OnRadiusChanged(int value) => value; }");
        var callbackConfig=new GenerationConfiguration { IncludeControls=["System.Windows.Controls.Button"], Rules=[new("Radius","int","1",Callbacks:"Changed")], Events=[] };
        var proposed=new GenerationEngine().Plan(controls,callbackConfig,SourceAnalysis.Analyse(temp,refs));
        Assert(proposed.Success,"Existence check should leave signature checking to semantic validation");
        File.Copy(Path.Combine(framework,"Properties","Property.cs"),Path.Combine(temp,"Property.cs"));
        var ds=Validation.CSharp(proposed,temp,Path.Combine(root,"Substrate.Core"),refs);
        Assert(ds.Any(d=>d.Code=="SG030" && d.IsError),"Incorrect callback signature was accepted");
        var malformed=plan with { Files=plan.Files.Select(f=>f.RelativePath.EndsWith(".cs")?f with { Content=f.Content+" invalid source !" }:f).ToArray() };
        var invalidDiagnostics=Validation.CSharp(malformed,framework,Path.Combine(root,"Substrate.Core"),refs); Assert(invalidDiagnostics.Any(d=>d.IsError));
        var original=File.ReadAllText(Path.Combine(framework,GenerationEngine.ControlsPath));
        try { OutputWriter.Write(malformed with { Diagnostics=invalidDiagnostics },temp); throw new Exception("Invalid output committed"); } catch(InvalidOperationException) { }
        Assert(File.ReadAllText(Path.Combine(framework,GenerationEngine.ControlsPath))==original);
    } finally { Directory.Delete(temp,true); }
});
Test("All six palettes expose exactly the same semantic keys",()=>{
    var palettes=Directory.GetFiles(Path.Combine(framework,"Themes","Palettes"),"*.xaml"); Assert(palettes.Length==6);
    XNamespace x="http://schemas.microsoft.com/winfx/2006/xaml";
    string[] Keys(string p)=>XDocument.Load(p).Root!.Elements().Select(e=>(string?)e.Attribute(x+"Key") ?? "").Order(StringComparer.Ordinal).ToArray();
    foreach(var p in palettes) Assert(Keys(p).SequenceEqual(Keys(palettes[0])));
    XDocument.Parse(plan.Files[1].Content); XDocument.Load(Path.Combine(framework,"Themes","Generic.xaml"));
});
System.Console.WriteLine($"{results.Count(r=>r.Item2)}/{results.Count} tests passed. Discovered {controls.Length}; eligible {controls.Count(c=>c.Eligible)}; generated {plan.Controls.Length}.");
return results.All(r=>r.Item2)?0:1;
[MethodImpl(MethodImplOptions.NoInlining)] static WeakReference MakeWeak() { var p=new Person(); p.Age=5; return new WeakReference(p); }
class Person : SubstrateObject
{
    private static readonly ObservableProperty<int> AgeProperty=ObservableProperty.Register<int,Person>(4,callbacks:PropertyCallbacks.Changing | PropertyCallbacks.Changed | PropertyCallbacks.Coerce | PropertyCallbacks.Validate);
    public readonly List<string> Trace=[];
    public int Age { get=>Get<int>(); set=>Set(value); }
    public string? Name { get=>Get<string?>(); set=>Set(value); }
    private void OnAgeChanging(int oldValue,int newValue)=>Trace.Add("changing");
    private void OnAgeChanged(int oldValue,int newValue)=>Trace.Add("changed");
    private int OnAgeCoerce(int value)=>Math.Min(value,120);
    private static bool OnAgeValidate(int value)=>value>=0;
}
sealed class ChildPerson : Person { }
