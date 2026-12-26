using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Substrate.DeveloperTools.Controls;
using Substrate.DeveloperTools.DependencyInjection;
using Substrate.DeveloperTools.Providers;
using Substrate.Logging;

namespace Substrate.WpfTests;

internal static partial class Program
{
    private static void VerifyLogs()
    {
        var services = new ServiceCollection();
        services.AddSubstrateDeveloperTools().AddSubstrateLogTool().AddSubstrateLogTool();
        using var provider = services.BuildServiceProvider();
        var logger = provider.GetRequiredService<ILogger<LogTool>>();
        logger.LogInformation("First");
        logger.LogWarning("Second");
        var tool = provider.GetServices<IDeveloperToolProvider>().Single();
        var model = ((LogView)tool.CreateView()).ViewModel;
        model.Refresh();
        Assert(model.LogEntries.Count == 2);
        model.ShowInformation = false;
        Assert(model.FilteredLogs.Cast<LogEntry>().Single().Message == "Second");
        model.ShowInformation = true;
        Assert(model.FilteredLogs.Cast<LogEntry>().Count() == 2);
        model.ClearCommand.Execute(null);
        Assert(model.FilteredLogs.IsEmpty && provider.GetRequiredService<LogStore>().LogEntries.Count == 0);
    }
}
