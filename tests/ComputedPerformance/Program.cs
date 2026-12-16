using System.Diagnostics;
using System.Runtime.InteropServices;
using Substrate.Core;

// Run each build in a fresh process. No computed registrations until after the first group.
Console.WriteLine($"{RuntimeInformation.FrameworkDescription}, {RuntimeInformation.ProcessArchitecture}, {Environment.ProcessorCount} logical processors");
ObservableProperty.Register<int, Stored>(name: "Value");
Measure("construct", count =>
{
    for (int i = 0; i < count; i++) GC.KeepAlive(new Plain());
});
Writes<Plain>("plain");
Writes<Stored>("stored");
ParallelWrites<Stored>("stored x4");

#if !PREVIEW2
ObservableProperty.RegisterComputed<Direct>(["Value"], "A");
ObservableProperty.RegisterComputed<Chain>(["Value"], "A");
ObservableProperty.RegisterComputed<Chain>(["A"], "B");
ObservableProperty.RegisterComputed<Diamond>(["Value"], "A");
ObservableProperty.RegisterComputed<Diamond>(["Value"], "B");
ObservableProperty.RegisterComputed<Diamond>(["A", "B"], "C");
Writes<Plain>("plain (mixed)");
Writes<Stored>("stored (mixed)");
Writes<Direct>("direct");
Writes<Chain>("chain");
Writes<Diamond>("diamond");
ParallelWrites<Diamond>("diamond x4");

// Invalidate via a new edge outside the measured interval. Reuse the same object and storage.
var cold = new Diamond();
cold.Write(1);
int generation = 0;
Measure("cold diamond", _ => cold.Write(generation + 1), 1, () =>
    ObservableProperty.RegisterComputed<Other>(["X"], $"Y{++generation}"));
#endif

static void Writes<T>(string name) where T : Model, new()
{
    var model = new T();
    Measure(name, model.Run);
}

static void ParallelWrites<T>(string name) where T : Model, new()
{
    T[] models = [new(), new(), new(), new()];
    Measure(name, count => Parallel.For(0, models.Length, i => models[i].Run(count / models.Length)),
        parallel: true);
}

static void Measure(string name, Action<int> run, int count = 400_000, Action? prepare = null, bool parallel = false)
{
    var times = new List<double>();
    var allocations = new List<double>();
    for (int sample = -3; sample < 11; sample++)
    {
        prepare?.Invoke();
        long bytes = GC.GetAllocatedBytesForCurrentThread();
        long start = Stopwatch.GetTimestamp();
        run(count);
        long elapsed = Stopwatch.GetTimestamp() - start;
        bytes = GC.GetAllocatedBytesForCurrentThread() - bytes;
        if (sample < 0) continue;
        times.Add(elapsed * 1e9 / Stopwatch.Frequency / count);
        allocations.Add((double)bytes / count);
    }
    times.Sort();
    allocations.Sort();
    Console.WriteLine($"{name,-18} {times[5],9:F1} ns/op  {(parallel ? "-" : allocations[5].ToString("F1")),8} B/op");
}

abstract class Model : SubstrateObject
{
    protected Model() => PropertyChanged += static (_, _) => { };
    public void Write(int value) => Set(value, "Value");
    public void Run(int count)
    {
        for (int i = 1; i <= count; i++) Write(i);
    }
}

sealed class Plain : Model;
sealed class Stored : Model;
#if !PREVIEW2
sealed class Direct : Model;
sealed class Chain : Model;
sealed class Diamond : Model;
sealed class Other : Model;
#endif
