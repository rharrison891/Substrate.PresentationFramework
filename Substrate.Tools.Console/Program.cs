using System.Text.Json;
using Substrate.Tools.Generation;

return await Run(args);

static async Task<int> Run(string[] args)
{
    try
    {
        if (args.Length == 0 || args[0] is "help" or "--help")
        {
            System.Console.WriteLine("Substrate generation tool\nCommands: discover, list, inspect <Full.Name>, rules, analyse, preview, generate, validate, report, init-config\nOptions: --root <solution directory> --config <json> --references <dir1;dir2> --build\nGenerate validates C# before writing. --build also validates a staged complete solution. Preview never writes.\nExit codes: 0 success, 1 diagnostics/build failure, 2 usage/environment error.");
            return 0;
        }
        var command = args[0];
        var allowed = new[] { "discover", "list", "inspect", "rules", "analyse", "preview", "generate", "validate", "report", "init-config" };
        if (!allowed.Contains(command))
            throw new ArgumentException("Unknown command: " + command);
        string? Option(string name)
        {
            var i = Array.IndexOf(args, name);
            if (i < 0)
                return null;
            if (i + 1 >= args.Length || args[i + 1].StartsWith("--"))
                throw new ArgumentException("Missing value for " + name);
            return args[i + 1];
        }
        for (var i = 1; i < args.Length; i++)
        {
            if (args[i] is "--root" or "--config" or "--references")
            {
                i++;
                if (i >= args.Length)
                    throw new ArgumentException("Missing option value.");
            }
            else if (args[i] == "--build")
                continue;
            else if (command == "inspect" && i == 1 && !args[i].StartsWith("--"))
                continue;
            else
                throw new ArgumentException("Unknown argument: " + args[i]);
        }
        var root = Path.GetFullPath(Option("--root") ?? Directory.GetCurrentDirectory());
        var configPath = Option("--config") ?? Path.Combine(root, "generation.json");
        if (command == "init-config")
        {
            if (File.Exists(configPath))
                throw new IOException("Configuration already exists.");
            File.WriteAllText(configPath, JsonSerializer.Serialize(new GenerationConfiguration(), GenerationConfiguration.Json) + "\n");
            return 0;
        }
        var config = File.Exists(configPath) ? GenerationConfiguration.Load(configPath) : new GenerationConfiguration();
        if (command == "rules")
        {
            System.Console.WriteLine(JsonSerializer.Serialize(config.Rules, GenerationConfiguration.Json));
            return 0;
        }
        var refs = ReferenceCatalog.Find(Option("--references")?.Split(';', StringSplitOptions.RemoveEmptyEntries) ?? []);
        var controls = new Discovery().Discover(refs);
        if (command is "discover" or "list")
        {
            foreach (var c in controls)
                System.Console.WriteLine(c.FullName + " : " + (c.Eligible ? "eligible" : c.Exclusion));
            System.Console.WriteLine($"Discovered {controls.Length}; eligible {controls.Count(c => c.Eligible)}; excluded {controls.Count(c => !c.Eligible)}.");
            return 0;
        }
        if (command == "inspect")
        {
            if (args.Length < 2)
                throw new ArgumentException("inspect requires a full native type name.");
            var control = controls.SingleOrDefault(c => c.FullName == args[1]) ?? throw new ArgumentException("Unknown control: " + args[1]);
            System.Console.WriteLine(JsonSerializer.Serialize(new
            {
                Control = control,
                ApplicableRules = config.Rules.Where(r => r.Applies(control))
            }, GenerationConfiguration.Json));
            return 0;
        }
        var framework = Path.Combine(root, "Substrate.PresentationFramework");
        var handwritten = SourceAnalysis.Analyse(framework, refs);
        if (command == "analyse")
        {
            System.Console.WriteLine(JsonSerializer.Serialize(handwritten, GenerationConfiguration.Json));
            return 0;
        }
        var plan = new GenerationEngine().Plan(controls, config, handwritten);
        if (command == "report")
        {
            System.Console.WriteLine(JsonSerializer.Serialize(new
            {
                Discovered = controls.Length,
                Eligible = controls.Count(c => c.Eligible),
                Generated = plan.Controls.Length,
                Controls = plan.Controls,
                Exclusions = controls.Where(c => !c.Eligible).Select(c => new { c.FullName, c.Exclusion }),
                EventExclusions = plan.ExcludedEvents,
                plan.Diagnostics
            }, GenerationConfiguration.Json));
            return plan.Success ? 0 : 1;
        }
        if (command == "preview")
        {
            foreach (var f in plan.Files)
                System.Console.WriteLine($"===== {f.RelativePath} =====\n{f.Content}");
            foreach (var d in plan.Diagnostics)
                System.Console.Error.WriteLine($"{d.Code}: {d.Message}");
            return plan.Success ? 0 : 1;
        }
        var diagnostics = plan.Diagnostics.Concat(Validation.CSharp(plan, framework, Path.Combine(root, "Substrate.Core"), refs)).ToList();
        if (args.Contains("--build") && diagnostics.All(d => !d.IsError))
            diagnostics.AddRange(await Validation.WpfBuild(plan, root));
        foreach (var diagnostic in diagnostics)
            System.Console.Error.WriteLine($"{diagnostic.Code}: {diagnostic.Message}");
        if (diagnostics.Any(d => d.IsError))
            return 1;
        if (command == "generate")
            OutputWriter.Write(plan, framework);
        System.Console.WriteLine($"{plan.Controls.Length} controls; {plan.ExcludedEvents.Length} event exclusions. C# validation passed. " + (command == "generate" ? "Generated output committed." : "No files changed."));
        return 0;
    }
    catch (Exception ex) { System.Console.Error.WriteLine(ex.Message); return 2; }
}
