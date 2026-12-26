using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Xml.Linq;
using Substrate.Core;
using Substrate.Core.Overlays;
using Substrate.Core.Services;
using Substrate.PresentationFramework.Overlays;
using Substrate.Tools.Generation;

static bool IsSolutionRoot(string path) =>
    File.Exists(Path.Combine(path, "Substrate.sln")) &&
    File.Exists(Path.Combine(path, "generation.json"));

static string? FindSolutionRoot(string start)
{
    for (DirectoryInfo? directory = new(start); directory is not null; directory = directory.Parent)
    {
        if (IsSolutionRoot(directory.FullName))
            return directory.FullName;
    }

    return null;
}

var root = args.Length > 0
    ? Path.GetFullPath(args[0])
    : FindSolutionRoot(Directory.GetCurrentDirectory()) ?? FindSolutionRoot(AppContext.BaseDirectory);

if (root is null || !IsSolutionRoot(root))
{
    Console.Error.WriteLine(root is null
        ? "Could not locate Substrate.sln and generation.json. Pass the solution directory as the first argument."
        : $"Expected Substrate.sln and generation.json in '{root}'. Pass the solution directory as the first argument.");
    return 2;
}
var results = new List<(string, bool)>();

void Test(string name, Action action)
{
    try
    {
        action();
        results.Add((name, true));
        Console.WriteLine("PASS " + name);
    }
    catch (Exception exception)
    {
        results.Add((name, false));
        Console.WriteLine($"FAIL {name}: {exception}");
    }
}

void Assert(bool value, string message = "Assertion failed")
{
    if (!value)
        throw new Exception(message);
}

#region Observable Properties

Test("Observable defaults, equality, notifications, isolation and callbacks", () =>
{
    var a = new Person();
    var b = new Person();
    var notifications = 0;
    a.PropertyChanged += (_, _) => notifications++;
    Assert(a.Age == 4 && b.Age == 4);
    a.Age = 7;
    Assert(a.Age == 7 && b.Age == 4 && notifications == 1);
    a.Age = 7;
    Assert(notifications == 1);
    a.Age = 200;
    Assert(a.Age == 120 && a.Trace.SequenceEqual(new[] { "changing", "changed", "changing", "changed" }));
    try
    {
        a.Age = -1;
        throw new Exception("Validation was ignored");
    }
    catch (ArgumentException) { }
    Assert(a.Age == 120);
});

Test("Observable unregistered lazy values and inheritance", () =>
{
    var p = new ChildPerson();
    Assert(p.Name == null);
    p.Name = "Rich";
    Assert(p.Name == "Rich" && p.Age == 4);
});

Test("Callback signature diagnostics", () =>
{
    try
    {
        ObservableProperty.Register<int, Person>(callbacks: PropertyCallbacks.Changed, name: "Missing");
        throw new Exception("Missing callback accepted");
    }
    catch (ArgumentException ex) { Assert(ex.Message.Contains("OnMissingChanged")); }
    try
    {
        CallbackResolver.Check(PropertyCallbacks.Changing, true);
        throw new Exception("WPF Changing accepted");
    }
    catch (ArgumentException) { }
});

Test("Observable instances are collectible", () =>
{
    var weak = MakeWeak();
    for (var i = 0; i < 5 && weak.IsAlive; i++)
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
    }
    Assert(!weak.IsAlive, "Static registry retains instance");
});

Test("Observable callbacks run at the documented storage boundaries", () =>
{
    var probe = new CallbackProbe();
    probe.PropertyChanged += (_, args) => probe.Trace.Add($"notify {args.PropertyName}={probe.Level}");
    Assert(probe.Level == 2 && probe.Trace.Count == 0);
    probe.Level = 20;
    Assert(probe.Trace.SequenceEqual(new[]
    {
        "coerce 20", "changing 2 to 10, current 2", "changed 2 to 10, current 10", "notify Level=10"
    }));
    probe.Trace.Clear();
    probe.Level = 11;
    Assert(probe.Trace.SequenceEqual(new[] { "coerce 11" }), "Equal coerced values raised change notifications.");
    probe.Trace.Clear();
    try
    {
        probe.Level = -1;
        throw new InvalidOperationException("The invalid input reached storage.");
    }
    catch (ArgumentException)
    {
        Assert(probe.Level == 10 && probe.Trace.Count == 0, "Validation should precede coercion and notifications.");
    }
});

#endregion

#region Commands and Overlays

Test("Commands enforce parameter types and cooperate with cancellation", () =>
{
    int total = 0;
    var command = new SubstrateCommand<int>(value => total += value, value => value > 0);
    command.Execute("4");
    command.Execute(null);
    command.Execute(-1);
    command.Execute(4);
    Assert(total == 4);

    var executions = 0;
    var asyncCommand = new AsyncSubstrateCommand<int>(async (value, token) =>
    {
        Assert(value == 3);
        executions++;
        await Task.Delay(Timeout.Infinite, token);
    });
    var running = asyncCommand.ExecuteAsync(3);
    Assert(asyncCommand.IsExecuting && asyncCommand.CanCancel && !asyncCommand.CanExecute(3));
    asyncCommand.ExecuteAsync(3).GetAwaiter().GetResult();
    Assert(executions == 1);
    asyncCommand.Cancel();
    running.GetAwaiter().GetResult();
    Assert(!asyncCommand.IsExecuting && !asyncCommand.CanCancel && asyncCommand.CanExecute(3));
});

Test("Overlays register by identity and dispatch visibility operations", () =>
{
    var service = new OverlayService();
    var first = new OverlayProbe();
    var second = new OverlayProbe();
    int registrations = 0;
    int visibilityChanges = 0;
    service.OverlaysChanged += (_, _) => registrations++;
    Assert(first == second);
    Assert(service.Register(first) && !service.Register(first) && service.Register(second));
    first.VisibilityChanged += (_, _) => visibilityChanges++;
    Assert(registrations == 2 && ReferenceEquals(service.Get<OverlayProbe>(), first));
    Assert(service.GetAll<OverlayProbe>().SequenceEqual(new[] { first, second }, ReferenceEqualityComparer.Instance));
    Assert(service.Show<OverlayProbe>() && first.IsVisible && !second.IsVisible);
    Assert(service.Toggle<OverlayProbe>() && !first.IsVisible && visibilityChanges == 2);
    first.Show();
    second.Show();
    service.HideAll();
    Assert(!first.IsVisible && !second.IsVisible && registrations == 2);
    Assert(service.Unregister(first) && !service.Unregister(first) && service.Unregister(second));
    Assert(registrations == 4 && !service.Toggle<OverlayProbe>());
});

#endregion

#region Control Discovery and Generation

var refs = ReferenceCatalog.Find();
var controls = new Discovery().Discover(refs);
Test("Roslyn inherited discovery and exclusions", () =>
{
    var box = controls.Single(c => c.FullName == "System.Windows.Controls.TextBox");
    Assert(box.Eligible);
    Assert(box.Properties.Any(p => p.Name == "Foreground") && box.Events.Any(e => e.Name == "TextChanged"));
    Assert(box.Fields.Any(f => f.Name == "TextProperty") && box.Methods.Any(m => m.IsVirtual));
    Assert(controls.Any(c => !c.Eligible && c.Exclusion!.Contains("Abstract")));
});

var framework = Path.Combine(root, "Substrate.PresentationFramework");
var handwritten = SourceAnalysis.Analyse(framework, refs);
var config = GenerationConfiguration.Load(Path.Combine(root, "generation.json"));
var plan = new GenerationEngine().Plan(controls, config, handwritten);

Test("Generated C# compiles independently of the tool", () =>
{
    var ds = Validation.CSharp(plan, framework, Path.Combine(root, "Substrate.Core"), refs);
    Assert(plan.Success && ds.All(d => !d.IsError), string.Join("\n", plan.Diagnostics.Concat(ds).Where(d => d.IsError)));
});

Test("Generated control regions contain members and describe command parameters", () =>
{
    var source = plan.Files.Single(file => file.RelativePath == GenerationEngine.ControlsPath).Content;
    Assert(!System.Text.RegularExpressions.Regex.IsMatch(source, @"#region [^\r\n]+\s+#endregion"));
    Assert(source.Contains("Overrides the Click event arguments passed to the command."));
});

Test("Generation is deterministic", () =>
{
    var again = new GenerationEngine().Plan(controls, config, handwritten);
    Assert(plan.Files.SequenceEqual(again.Files));
});
foreach (var f in plan.Files)
    Test("Checked-in output matches plan: " + f.RelativePath, () =>
    {
        string Normalize(string text) => text.Replace("\r\n", "\n").Replace("\r", "\n");
        var actual = Normalize(File.ReadAllText(Path.Combine(framework, f.RelativePath)));
        var expected = Normalize(f.Content);
        if (actual != expected)
        {
            var a = actual.Split('\n');
            var b = expected.Split('\n');
            var i = 0;
            while (i < Math.Min(a.Length, b.Length) && a[i] == b[i])
                i++;
            throw new Exception($"Stale generated output at line {i + 1}. Checked in: {a.ElementAtOrDefault(i) ?? "<EOF>"}; expected: {b.ElementAtOrDefault(i) ?? "<EOF>"}. Review generator preview before regenerating.");
        }
    });

Test("HoverForeground rule requires no engine changes", () =>
{
    var noHover = GenerationConfiguration.Load(Path.Combine(root, "generation.json"));
    noHover.Rules = noHover.Rules.Where(r => r.Name != "HoverForeground").ToArray();
    var before = new GenerationEngine().Plan(controls, noHover, handwritten);
    Assert(!before.Files[0].Content.Contains(" HoverForeground ") && plan.Files[0].Content.Contains(" HoverForeground "));
});

Test("Handwritten member and generated collision handling", () =>
{
    var manual = new HandwrittenType(config.Namespace + ".SubstrateButton", true, ["HoverForeground"], []);
    var p = new GenerationEngine().Plan(controls, config, [manual]);
    Assert(p.Diagnostics.Any(d => d.Code == "SG100" && d.Message.Contains("HoverForeground")));
    var invalid = GenerationConfiguration.Load(Path.Combine(root, "generation.json"));
    invalid.Rules = [.. invalid.Rules, invalid.Rules[0]];
    Assert(!new GenerationEngine().Plan(controls, invalid, []).Success);
});

Test("Safe regeneration preserves handwritten files and refuses unowned output", () =>
{
    var temp = Path.Combine(Path.GetTempPath(), "substrate-tests-" + Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(temp);
    try
    {
        File.WriteAllText(Path.Combine(temp, "Manual.cs"), "keep");
        OutputWriter.Write(plan, temp);
        OutputWriter.Write(plan, temp);
        Assert(File.ReadAllText(Path.Combine(temp, "Manual.cs")) == "keep");
        var source = File.ReadAllText(Path.Combine(temp, GenerationEngine.ControlsPath));
        File.WriteAllText(Path.Combine(temp, GenerationEngine.StylesPath), "handwritten");
        try
        {
            OutputWriter.Write(plan, temp);
            throw new Exception("Overwrote unowned file");
        }
        catch (InvalidOperationException) { }
        Assert(File.ReadAllText(Path.Combine(temp, GenerationEngine.ControlsPath)) == source);
        Assert(File.ReadAllText(Path.Combine(temp, GenerationEngine.StylesPath)) == "handwritten");
        var invalid = plan with
        {
            Diagnostics = [new("TEST", "invalid")]
        };
        try
        {
            OutputWriter.Write(invalid, temp);
            throw new Exception("Invalid plan committed");
        }
        catch (InvalidOperationException) { }
    }
    finally { Directory.Delete(temp, true); }
});

Test("Handwritten discovery excludes generated headers and directories", () =>
{
    var temp = Path.Combine(Path.GetTempPath(), "substrate-source-" + Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(Path.Combine(temp, "Generated"));
    try
    {
        File.WriteAllText(Path.Combine(temp, "Manual.cs"), "namespace Fixture; public partial class Example { private int field; public int Name { get; set; } public void OnChanged() {} public Example() {} }");
        File.WriteAllText(Path.Combine(temp, "Generated", "Old.cs"), "namespace Fixture; public partial class Ignored {} ");
        File.WriteAllText(Path.Combine(temp, "Old.cs"), GenerationEngine.Header + "\nnamespace Fixture; public partial class AlsoIgnored {} ");
        var types = SourceAnalysis.Analyse(temp, refs);
        Assert(types.Length == 1 && types[0].IsPartial && types[0].Constructors.Length == 1);
        Assert(types[0].Members.Order().SequenceEqual(new[] { "Name", "OnChanged", "field" }.Order()));
    }
    finally { Directory.Delete(temp, true); }
});

Test("Explicit control rule overrides broad rules", () =>
{
    var overrideConfig = GenerationConfiguration.Load(Path.Combine(root, "generation.json"));
    overrideConfig.Rules = [.. overrideConfig.Rules, new PropertyRule("CornerRadius", "global::System.Windows.CornerRadius", "new global::System.Windows.CornerRadius(12)", OnlyControl: "System.Windows.Controls.Button")];
    var proposed = new GenerationEngine().Plan(controls, overrideConfig, []);
    Assert(proposed.Success);
    Assert(proposed.Files[0].Content.Contains("CornerRadius(12)"));
});

Test("Callback signature and malformed C# validation preserve existing output", () =>
{
    var temp = Path.Combine(Path.GetTempPath(), "substrate-validation-" + Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(temp);
    try
    {
        File.WriteAllText(Path.Combine(temp, "Callbacks.cs"), "namespace Substrate.PresentationFramework.Controls; public partial class SubstrateButton { private int OnRadiusChanged(int value) => value; }");
        var callbackConfig = new GenerationConfiguration { IncludeControls = ["System.Windows.Controls.Button"], Rules = [new("Radius", "int", "1", Callbacks: "Changed")], Events = [] };
        var proposed = new GenerationEngine().Plan(controls, callbackConfig, SourceAnalysis.Analyse(temp, refs));
        Assert(proposed.Success, "Existence check should leave signature checking to semantic validation");
        File.Copy(Path.Combine(framework, "Properties", "Property.cs"), Path.Combine(temp, "Property.cs"));
        var ds = Validation.CSharp(proposed, temp, Path.Combine(root, "Substrate.Core"), refs);
        Assert(ds.Any(d => d.Code == "SG030" && d.IsError), "Incorrect callback signature was accepted");
        var malformed = plan with
        {
            Files = plan.Files.Select(f => f.RelativePath.EndsWith(".cs") ? f with { Content = f.Content + " invalid source !" } : f).ToArray()
        };
        var invalidDiagnostics = Validation.CSharp(malformed, framework, Path.Combine(root, "Substrate.Core"), refs);
        Assert(invalidDiagnostics.Any(d => d.IsError));
        var original = File.ReadAllText(Path.Combine(framework, GenerationEngine.ControlsPath));
        try
        {
            OutputWriter.Write(malformed with
            {
                Diagnostics = invalidDiagnostics
            }, temp);
            throw new Exception("Invalid output committed");
        }
        catch (InvalidOperationException) { }
        Assert(File.ReadAllText(Path.Combine(framework, GenerationEngine.ControlsPath)) == original);
    }
    finally { Directory.Delete(temp, true); }
});

#endregion

#region Theme Resources

Test("Built-in palettes expose the complete semantic contract", () =>
{
    var palettes = Directory.GetFiles(Path.Combine(framework, "Themes", "Palettes"), "*.xaml");
    string[] requiredNames = ["Default", "Dark", "Light", "Spring", "Summer", "Autumn", "Winter"];
    Assert(requiredNames.All(n => palettes.Any(p => Path.GetFileNameWithoutExtension(p) == n)), "Missing built-in palette");
    XNamespace x = "http://schemas.microsoft.com/winfx/2006/xaml";
    string[] requiredKeys = [
        "Theme.Icon",
        "Theme.DisplayName",
        "Theme.Description",
        "Theme.Author",
        "Substrate.Color.Primary",
        "Substrate.Brush.Primary",
        "Substrate.Color.Secondary",
        "Substrate.Brush.Secondary",
        "Substrate.Color.Accent",
        "Substrate.Brush.Accent",
        "Substrate.Color.Background",
        "Substrate.Brush.Background",
        "Substrate.Color.Surface",
        "Substrate.Brush.Surface",
        "Substrate.Color.Foreground",
        "Substrate.Brush.Foreground",
        "Substrate.Color.MutedForeground",
        "Substrate.Brush.MutedForeground",
        "Substrate.Color.Border",
        "Substrate.Brush.Border",
        "Substrate.Color.Hover",
        "Substrate.Brush.Hover",
        "Substrate.Color.Pressed",
        "Substrate.Brush.Pressed",
        "Substrate.Brush.PressedForeground",
        "Substrate.Color.Selection",
        "Substrate.Brush.Selection",
        "Substrate.Color.SelectionForeground",
        "Substrate.Brush.SelectionForeground",
        "Substrate.Color.Focus",
        "Substrate.Brush.Focus",
        "Substrate.Color.Disabled",
        "Substrate.Brush.Disabled",
        "Substrate.Color.DisabledForeground",
        "Substrate.Brush.DisabledForeground",
        "Substrate.Color.Success",
        "Substrate.Brush.Success",
        "Substrate.Color.Warning",
        "Substrate.Brush.Warning",
        "Substrate.Color.Error",
        "Substrate.Brush.Error",
        "Substrate.Color.Information",
        "Substrate.Brush.Information",
        "Substrate.CornerRadius",
        "Substrate.Spacing.Small",
        "Substrate.Spacing.Normal",
        "Substrate.Spacing.Large",
        "Substrate.FontFamily",
        "Substrate.FontSize",
    ];
    Dictionary<string, string>? baseline = null;
    foreach (var p in palettes.Order(StringComparer.Ordinal))
    {
        var entries = XDocument.Load(p).Root!.Elements().Where(e => e.Attribute(x + "Key") != null).ToArray();
        var map = entries.ToDictionary(e => e.Attribute(x + "Key")!.Value, e => e.Name.ToString(), StringComparer.Ordinal);
        Assert(requiredKeys.All(map.ContainsKey), p + ": missing keys: " + string.Join(", ", requiredKeys.Where(k => !map.ContainsKey(k))));
        baseline ??= map;
        Assert(map.Count == baseline.Count && baseline.All(k => map.TryGetValue(k.Key, out var type) && type == k.Value), p + ": inconsistent keys or resource types");
        foreach (var key in new[] { "Theme.DisplayName", "Theme.Description", "Theme.Author" })
            Assert(!string.IsNullOrWhiteSpace(entries.Single(e => e.Attribute(x + "Key")!.Value == key).Value), p + ": empty " + key);
    }
    foreach (var directory in new[] { "Themes", "Controls", "Generated" })
    {
        foreach (var file in Directory.EnumerateFiles(Path.Combine(framework, directory), "*.xaml", SearchOption.AllDirectories))
        {
            var attributes = XDocument.Load(file).Descendants().Attributes().ToArray();
            Assert(!attributes.Any(a => a.IsNamespaceDeclaration && a.Value == "https://substrate.dev/wpf"),
                $"{file} uses the public namespace in a framework dictionary.");
            const string prefix = "{DynamicResource Substrate.";
            var keys = attributes.Select(a => a.Value)
                .Where(value => value.StartsWith(prefix, StringComparison.Ordinal) && value.EndsWith('}'))
                .Select(value => value["{DynamicResource ".Length..^1]);
            Assert(keys.All(baseline!.ContainsKey), $"{file}: missing palette keys {string.Join(", ", keys.Where(key => !baseline!.ContainsKey(key)))}");
        }
    }
    XDocument.Parse(plan.Files[1].Content);
    XDocument.Load(Path.Combine(framework, "Themes", "Generic.xaml"));
});

#endregion

#region Command Concurrency and Navigation

Test("Concurrent async calls start one operation and failure releases the command", () =>
{
    using var entered = new Barrier(2);
    var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
    int count = 0;
    var command = new AsyncSubstrateCommand<int>(_ =>
    {
        Interlocked.Increment(ref count);
        return release.Task;
    }, _ => entered.SignalAndWait(TimeSpan.FromSeconds(5)));
    var calls = Enumerable.Range(0, 2).Select(_ => Task.Run(() => command.ExecuteAsync(1))).ToArray();
    try
    {
        Assert(Task.WaitAny(calls, 6000) >= 0 && SpinWait.SpinUntil(() => Volatile.Read(ref count) == 1, 1000) && command.IsExecuting);
    }
    finally { release.SetResult(); Task.WaitAll(calls); }
    Assert(!command.IsExecuting && count == 1);
    int changes = 0;
    var fault = new AsyncSubstrateCommand(() => Task.FromException(new FormatException()));
    fault.CanExecuteChanged += (_, _) => changes++;
    try
    {
        fault.ExecuteAsync().GetAwaiter().GetResult();
        throw new Exception("Exception lost");
    }
    catch (FormatException) { Assert(changes == 2 && fault.CanExecute(null)); }
    Exception? reported = null;
    fault.ExecutionFailed += (_, error) => reported = error;
    fault.Execute(null);
    Assert(reported is FormatException && changes == 4);
    object? argument = new();
    new SubstrateCommand<string>(value => argument = value).Execute(null);
    Assert(argument == null);
});

Test("Navigation retains exact instance identity and rolls back failed replacements", () =>
{
    var service = new NavigationService();
    var first = new EqualView();
    var other = new EqualView();
    bool Run(Task<bool> task) => task.GetAwaiter().GetResult();
    Assert(Run(service.NavigateToAsync(first)) && Run(service.NavigateToAsync(other)));
    Assert(ReferenceEquals(other, service.CurrentViewModel) && ReferenceEquals(other, service.CurrentEntry!.ViewModel));
    Assert(Run(service.GoBackAsync()) && Run(service.RefreshAsync()) && service.CanGoForward);
    try
    {
        Run(service.ReplaceAsync(new BrokenView()));
        throw new Exception("Failure lost");
    }
    catch (FormatException) { Assert(!service.IsNavigating && service.CanGoForward && ReferenceEquals(service.CurrentViewModel, first)); }
    Assert(Run(service.ReplaceAsync(other)) && !service.CanGoForward && !service.CanGoBack);
});

Test("Navigation history, parameters and veto", () =>
{
    var service = new NavigationService();
    var first = new NavigationProbe();
    var second = new NavigationProbe();
    bool Run(Task<bool> task) => task.GetAwaiter().GetResult();
    Assert(Run(service.NavigateToAsync(first, "first")) && Equals(first.Parameter, "first"));
    first.Allow = false;
    Assert(!Run(service.NavigateToAsync(second)) && ReferenceEquals(service.CurrentViewModel, first) && !service.IsNavigating);
    first.Allow = true;
    Assert(Run(service.NavigateToAsync(second, "second")) && service.CanGoBack);
    Assert(Run(service.GoBackAsync()) && ReferenceEquals(service.CurrentViewModel, first) && service.CanGoForward);
    Assert(Run(service.GoForwardAsync()) && ReferenceEquals(service.CurrentViewModel, second));
    service.ClearHistory();
    Assert(!service.CanGoBack && !service.CanGoForward);
});

#endregion

System.Console.WriteLine($"{results.Count(r => r.Item2)}/{results.Count} tests passed. Discovered {controls.Length}; eligible {controls.Count(c => c.Eligible)}; generated {plan.Controls.Length}.");
return results.All(r => r.Item2) ? 0 : 1;

[MethodImpl(MethodImplOptions.NoInlining)]
static WeakReference MakeWeak()
{
    var person = new Person { Age = 5 };
    return new WeakReference(person);
}

class Person : SubstrateObject
{
    private static readonly ObservableProperty<int> AgeProperty = ObservableProperty.Register<int, Person>(4, callbacks: PropertyCallbacks.Changing | PropertyCallbacks.Changed | PropertyCallbacks.Coerce | PropertyCallbacks.Validate);
    public readonly List<string> Trace = [];
    public int Age
    {
        get => Get<int>(); set => Set(value);
    }

    public string? Name
    {
        get => Get<string?>(); set => Set(value);
    }

    private void OnAgeChanging(int oldValue, int newValue) => Trace.Add("changing");
    private void OnAgeChanged(int oldValue, int newValue) => Trace.Add("changed");
    private int OnAgeCoerce(int value) => Math.Min(value, 120);
    private static bool OnAgeValidate(int value) => value >= 0;
}
sealed class ChildPerson : Person
{
}

sealed class EqualView : SubstrateViewModel
{
    public override bool Equals(object? other) => other is EqualView;
    public override int GetHashCode() => 0;
}
sealed class BrokenView : SubstrateViewModel
{
    public override Task OnNavigatedToAsync(object? parameter) => throw new FormatException();
}

sealed class CallbackProbe : SubstrateObject
{
    private static readonly ObservableProperty<int> LevelProperty =
        ObservableProperty.Register<int, CallbackProbe>(
            2,
            changing: (owner, oldValue, value) => owner.Trace.Add($"changing {oldValue} to {value}, current {owner.Level}"),
            changed: (owner, oldValue, value) => owner.Trace.Add($"changed {oldValue} to {value}, current {owner.Level}"),
            coerce: (owner, value) =>
            {
                owner.Trace.Add($"coerce {value}");
                return Math.Min(value, 10);
            },
            validate: value => value >= 0);

    public List<string> Trace { get; } = [];
    public int Level
    {
        get => Get<int>(); set => Set(value);
    }
}

sealed record OverlayProbe : IOverlayable
{
    public bool IsVisible
    {
        get; private set;
    }

    public event EventHandler? VisibilityChanged;

    public void Show() => SetVisibility(true);
    public void Hide() => SetVisibility(false);

    private void SetVisibility(bool visible)
    {
        if (IsVisible == visible)
            return;

        IsVisible = visible;
        VisibilityChanged?.Invoke(this, EventArgs.Empty);
    }
}

sealed class NavigationProbe : SubstrateViewModel
{
    public bool Allow = true;
    public object? Parameter;
    public override Task<bool> CanNavigateFromAsync() => Task.FromResult(Allow);
    public override Task OnNavigatedToAsync(object? parameter)
    {
        Parameter = parameter;
        return Task.CompletedTask;
    }
}
