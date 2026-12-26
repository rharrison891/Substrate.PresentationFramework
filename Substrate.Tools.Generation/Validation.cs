using System.Diagnostics;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Substrate.Tools.Generation;

/// <summary>Validates the complete framework plus proposed files, never just isolated declarations.</summary>
public static class Validation
{
    /// <summary>Compiles the proposed C# sources with the framework and reports diagnostics.</summary>
    public static Diagnostic[] CSharp(GenerationPlan plan, string frameworkRoot, string coreRoot, string[] references)
    {
        var trees = SourceAnalysis.SourceFiles(frameworkRoot).Concat(SourceAnalysis.SourceFiles(coreRoot))
            .Select(p => CSharpSyntaxTree.ParseText(File.ReadAllText(p), path: p)).ToList();
        trees.Add(CSharpSyntaxTree.ParseText("global using System; global using System.Collections.Generic; global using System.Linq; global using System.Threading; global using System.Threading.Tasks; global using System.IO;"));
        trees.AddRange(plan.Files.Where(f => f.RelativePath.EndsWith(".cs", StringComparison.Ordinal)).Select(f => CSharpSyntaxTree.ParseText(f.Content, path: f.RelativePath)));
        var compilation = CSharpCompilation.Create("Substrate.Validation", trees, ReferenceCatalog.Metadata(references), new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable));
        using var stream = new MemoryStream();
        var diagnostics = compilation.Emit(stream).Diagnostics.Where(d => d.Severity is DiagnosticSeverity.Error or DiagnosticSeverity.Warning)
            .Select(d => new Diagnostic(d.Id, d.ToString(), d.Severity == DiagnosticSeverity.Error)).ToList();
        foreach (var tree in trees.Where(t => t.FilePath == GenerationEngine.ControlsPath))
        {
            var model = compilation.GetSemanticModel(tree);
            foreach (var field in tree.GetRoot().DescendantNodes().OfType<FieldDeclarationSyntax>())
            {
                var registration = field.DescendantNodes().OfType<InvocationExpressionSyntax>().FirstOrDefault();
                var generic = registration?.DescendantNodes().OfType<GenericNameSyntax>().FirstOrDefault(g => g.Identifier.ValueText == "Register");
                var callbackArgument = registration?.ArgumentList.Arguments.FirstOrDefault(a => a.NameColon?.Name.Identifier.ValueText == "callbacks");
                if (generic == null || callbackArgument == null)
                    continue;
                var propertyType = model.GetTypeInfo(generic.TypeArgumentList.Arguments[0]).Type;
                var owner = model.GetDeclaredSymbol(field.Parent as ClassDeclarationSyntax ?? throw new InvalidOperationException()) as INamedTypeSymbol;
                var propertyName = field.Declaration.Variables[0].Identifier.ValueText[..^8];
                foreach (var callback in callbackArgument.DescendantNodes().OfType<MemberAccessExpressionSyntax>().Select(m => m.Name.Identifier.ValueText).Where(n => n is "Changed" or "Coerce" or "Validate").Distinct())
                {
                    var name = "On" + propertyName + callback;
                    var methods = owner!.GetMembers(name).OfType<IMethodSymbol>();
                    bool Valid(IMethodSymbol method) => !method.IsGenericMethod && method.IsStatic == (callback == "Validate") &&
                        method.Parameters.All(p => p.RefKind == RefKind.None && SymbolEqualityComparer.Default.Equals(p.Type, propertyType)) &&
                        method.Parameters.Length == (callback == "Changed" ? 2 : 1) &&
                        (callback == "Changed" ? method.ReturnsVoid : callback == "Validate" ? method.ReturnType.SpecialType == SpecialType.System_Boolean : SymbolEqualityComparer.Default.Equals(method.ReturnType, propertyType));
                    if (methods.Count(Valid) != 1)
                        diagnostics.Add(new("SG030", $"{owner.Name}.{name}: callback requires exact {(callback == "Validate" ? "static" : "instance")} signature for {propertyType}, with {(callback == "Changed" ? 2 : 1)} value argument(s)."));
                }
            }
        }
        return diagnostics.ToArray();
    }

    /// <summary>Builds a temporary copy with proposed output before changing live generated files.</summary>
    public static async Task<Diagnostic[]> WpfBuild(GenerationPlan plan, string solutionRoot)
    {
        var stage = Path.Combine(Path.GetTempPath(), "substrate-validate-" + Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(stage);
            foreach (var file in Directory.EnumerateFiles(solutionRoot, "*", SearchOption.AllDirectories))
            {
                var relative = Path.GetRelativePath(solutionRoot, file);
                if (relative.Split(Path.DirectorySeparatorChar).Any(s => s is "bin" or "obj" or ".git" or ".vs" or "Packages" or "artifacts") || relative.EndsWith(".zip") || relative.EndsWith(".lock"))
                    continue;
                var target = Path.Combine(stage, relative);
                Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                File.Copy(file, target);
            }
            foreach (var file in plan.Files)
            {
                var path = Path.Combine(stage, "Substrate.PresentationFramework", file.RelativePath);
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                File.WriteAllText(path, file.Content);
            }
            var info = new ProcessStartInfo(Environment.GetEnvironmentVariable("DOTNET_HOST_PATH") ?? "dotnet") { WorkingDirectory = stage, RedirectStandardOutput = true, RedirectStandardError = true };
            info.ArgumentList.Add("build");
            info.ArgumentList.Add("Substrate.sln");
            info.ArgumentList.Add("--nologo");
            info.ArgumentList.Add("-m:1");
            info.ArgumentList.Add("-p:UseSharedCompilation=false");
            using var process = Process.Start(info) ?? throw new InvalidOperationException("Unable to start dotnet.");
            var output = process.StandardOutput.ReadToEndAsync();
            var error = process.StandardError.ReadToEndAsync();
            using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(4));
            try
            {
                await process.WaitForExitAsync(timeout.Token);
            }
            catch (OperationCanceledException) { process.Kill(true); throw new TimeoutException("Staged WPF build timed out."); }
            var log = await output + await error;
            return process.ExitCode == 0 ? [new("SG200", "Staged solution build passed.", false)] : [new("SG020", log)];
        }
        finally { if (Directory.Exists(stage)) Directory.Delete(stage, true); }
    }
}
