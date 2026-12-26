using Microsoft.CodeAnalysis;

namespace Substrate.Tools.Generation;

/// <summary>Locates installed SDK reference packs; accepts explicit directories for repeatable CI.</summary>
public static class ReferenceCatalog
{
    /// <summary>Returns reference assembly paths from the supplied roots or installed reference packs.</summary>
    public static string[] Find(params string[] roots)
    {
        if (roots.Length == 0)
        {
            var sdkRoot = Environment.GetEnvironmentVariable("DOTNET_ROOT") ?? Path.GetFullPath(Path.Combine(System.Runtime.InteropServices.RuntimeEnvironment.GetRuntimeDirectory(), "..", "..", ".."));
            roots = new[] { Path.Combine(sdkRoot, "packs", "Microsoft.NETCore.App.Ref"), Path.Combine(sdkRoot, "packs", "Microsoft.WindowsDesktop.App.Ref") };
        }
        var files = new List<string>();
        foreach (var root in roots)
        {
            if (!Directory.Exists(root))
                throw new DirectoryNotFoundException($"Reference pack not found: {root}. Install .NET 10 SDK and Windows Desktop targeting pack, or use --references directory1;directory2.");
            var dir = Directory.Exists(Path.Combine(root, "ref")) ? root :
                Directory.EnumerateDirectories(root).Where(p => Version.TryParse(Path.GetFileName(p), out var version) && version.Major == 10).OrderByDescending(p => Version.Parse(Path.GetFileName(p))).FirstOrDefault() ?? root;
            if (Directory.Exists(Path.Combine(dir, "ref")))
                dir = Directory.EnumerateDirectories(Path.Combine(dir, "ref")).OrderByDescending(p => p, StringComparer.Ordinal).First();
            files.AddRange(Directory.EnumerateFiles(dir, "*.dll", SearchOption.TopDirectoryOnly));
        }
        if (!files.Any(p => Path.GetFileName(p) == "PresentationFramework.dll"))
            throw new InvalidOperationException("PresentationFramework.dll reference assembly is required.");
        return files.Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();
    }

    internal static MetadataReference[] Metadata(IEnumerable<string> files) => files.Select(p => MetadataReference.CreateFromFile(p)).ToArray();
}
