using System.ComponentModel;

namespace Substrate.Core.Tests.Properties;

/// <summary>Exercises inheritance, metadata lifetime and dispatch plan invalidation.</summary>
[TestClass]
public class ComputedRegistrationTests
{
    #region Test Fixtures

    private class Model : SubstrateObject
    {
        public List<string> Names { get; } = [];
        public Model() => PropertyChanged += (_, e) => Names.Add(e.PropertyName!);
        public int Value { get => Get<int>(); set => Set(value); }
        public void Notify(string name) => OnPropertyChanged(name);
    }

    private class Base<T> : Model;
    private sealed class Child<T> : Base<T>;
    private sealed class Sibling<T> : Base<T>;

    #endregion

    #region Registration and Metadata

    private sealed class Conflict;

    /// <summary>Checks name collisions between ancestors and descendants while allowing sibling reuse.</summary>
    [TestMethod]
    public void ComputedNamesConflictInBothDirectionsOnlyWithinOneLineage()
    {
        ObservableProperty.RegisterComputed<Base<Conflict>>(["Value"], "A");
        Assert.ThrowsExactly<ArgumentException>(() =>
            ObservableProperty.RegisterComputed<Child<Conflict>>(["Other"], "AProperty"));
        Assert.ThrowsExactly<ArgumentException>(() =>
            ObservableProperty.Register<int, Child<Conflict>>(name: "A"));

        ObservableProperty.RegisterComputed<Child<Conflict>>(["Value"], "B");
        Assert.ThrowsExactly<ArgumentException>(() =>
            ObservableProperty.RegisterComputed<Base<Conflict>>(["Value"], "B"));
        Assert.ThrowsExactly<ArgumentException>(() =>
            ObservableProperty.Register<int, Base<Conflict>>(name: "B"));
        ObservableProperty.RegisterComputed<Sibling<Conflict>>(["Other"], "B");
        var model = new Sibling<Conflict> { Value = 1 };
        CollectionAssert.AreEqual(new[] { "Value", "A" }, model.Names);
        model.Notify("Other");
        CollectionAssert.AreEqual(new[] { "Value", "A", "Other", "B" }, model.Names);
    }

    private sealed class Stored;

    /// <summary>Checks nearest stored defaults and conflicts with computed registrations.</summary>
    [TestMethod]
    public void StoredRegistrationsKeepNearestDefaultAndExcludeComputedNames()
    {
        ObservableProperty.Register<int, Base<Stored>>(1, name: "Value");
        Assert.ThrowsExactly<ArgumentException>(() =>
            ObservableProperty.RegisterComputed<Child<Stored>>(["X"], "Value"));

        ObservableProperty.Register<int, Child<Stored>>(2, name: "Value");
        ObservableProperty.Register<int, Child<Stored>>(name: "Other");
        Assert.ThrowsExactly<ArgumentException>(() =>
            ObservableProperty.RegisterComputed<Base<Stored>>(["Value"], "Other"));

        Assert.AreEqual(1, new Base<Stored>().Value);
        Assert.AreEqual(2, new Child<Stored>().Value);
        Assert.AreEqual(1, new Sibling<Stored>().Value);
    }

    private sealed class Late;

    /// <summary>Checks cached reads and metadata lookup on subsequent writes.</summary>
    [TestMethod]
    public void FirstReadKeepsItsDefaultButLaterWritesResolveNewMetadata()
    {
        var model = new Child<Late>();
        Assert.AreEqual(0, model.Value);
        ObservableProperty.Register<int, Base<Late>>(7, name: "Value",
            coerce: (_, value) => Math.Min(10, value));
        ObservableProperty.RegisterComputed<Base<Late>>(["Value"], "Result");
        Assert.AreEqual(0, model.Value);
        Assert.AreEqual(7, new Child<Late>().Value);
        model.Value = 12;
        Assert.AreEqual(10, model.Value);
        CollectionAssert.AreEqual(new[] { "Value", "Result" }, model.Names);
    }

    private sealed class Invalid;

    /// <summary>Checks that failed registration leaves the name available for reuse.</summary>
    [TestMethod]
    public void InvalidInputDoesNotReserveTheName()
    {
        static void Register(string[] sources, string name = "A") =>
            ObservableProperty.RegisterComputed<Base<Invalid>>(sources, name);

        Assert.ThrowsExactly<ArgumentNullException>(() => Register(null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => Register(["Value", null!]));
        Assert.ThrowsExactly<ArgumentNullException>(() => Register(["Value"], null!));
        Assert.ThrowsExactly<ArgumentException>(() => Register([]));
        Assert.ThrowsExactly<ArgumentException>(() => Register([" "]));
        Assert.ThrowsExactly<ArgumentException>(() => Register(["Property"]));
        Assert.ThrowsExactly<ArgumentException>(() => Register(["Value"], "Property"));
        Assert.ThrowsExactly<ArgumentException>(() => Register(["AProperty"]));
        Register(["Value"]);
        CollectionAssert.AreEqual(new[] { "Value", "A" }, new Base<Invalid> { Value = 1 }.Names);
    }

    private sealed class Snapshot;

    /// <summary>Checks that normalized dependency names are immutable and compared ordinally.</summary>
    [TestMethod]
    public void NormalizedMetadataIsAnImmutableOrdinalSnapshot()
    {
        string[] input = ["ValueProperty", "Value", "value", "Value"];
        var registration = ObservableProperty.RegisterComputed<Base<Snapshot>>(input, "AProperty");
        input[0] = "Other";
        Assert.AreEqual(typeof(Base<Snapshot>), registration.OwnerType);
        Assert.AreEqual("A", registration.Name);
        CollectionAssert.AreEqual(new[] { "Value", "value" }, registration.NotifyOn.ToArray());
        Assert.ThrowsExactly<NotSupportedException>(() =>
            ((IList<string>)registration.NotifyOn)[0] = "Other");
        var model = new Base<Snapshot> { Value = 1 };
        model.Notify("Other");
        model.Notify("value");
        CollectionAssert.AreEqual(new[] { "Value", "A", "Other", "value", "A" }, model.Names);
    }

    #endregion

    #region Type Initialization

    private class LazyBase : Model
    {
        public static readonly ComputedProperty DoubleProperty =
            ObservableProperty.RegisterComputed<LazyBase>([nameof(Value)]);
        public int Double => Value * 2;
    }

    private sealed class LazyChild : LazyBase
    {
        public static readonly ObservableProperty<int> ValueProperty =
            ObservableProperty.Register<int, LazyChild>(4);
        public static readonly ComputedProperty LabelProperty =
            ObservableProperty.RegisterComputed<LazyChild>([nameof(Double)]);
        public string Label => $"Total {Double}";
    }

    /// <summary>Checks that a derived lookup initializes dependency declarations on the base type.</summary>
    [TestMethod]
    public void DerivedStoredHitStillInitializesBaseDependencies()
    {
        var model = new LazyChild { Value = 6 };
        CollectionAssert.AreEqual(new[] { "Value", "Double", "Label" }, model.Names);
        Assert.AreEqual("Total 12", model.Label);
    }

    private sealed class Manual : Model
    {
        public static readonly ComputedProperty ResultProperty =
            ObservableProperty.RegisterComputed<Manual>(["External"]);
    }

    /// <summary>Checks that a manual first notification initializes the model and broadcasts once.</summary>
    [TestMethod]
    public void FirstManualNotificationInitializesStaticFieldsAndBroadcastsOnce()
    {
        var model = new Manual();
        model.Notify("External");
        model.Notify("");
        CollectionAssert.AreEqual(new[] { "External", "Result", "" }, model.Names);
    }

    private sealed class InvalidInitializer : Model
    {
        static InvalidInitializer() =>
            ObservableProperty.RegisterComputed<InvalidInitializer>(["A"], "A");
    }

    /// <summary>Checks that type initialization retains the original registration exception.</summary>
    [TestMethod]
    public void InvalidStaticRegistrationPreservesInnerError()
    {
        var error = Assert.ThrowsExactly<TypeInitializationException>(() => new InvalidInitializer());
        Assert.IsInstanceOfType<ArgumentException>(error.InnerException);
    }

    #endregion

    #region Dispatch Plans

    private sealed class Cycle;

    /// <summary>Checks that a late cycle blocks only writes that can reach it.</summary>
    [TestMethod]
    public void LateInheritedCycleFailsBeforeChangingOnlyForReachableSources()
    {
        bool changing = false;
        ObservableProperty.Register<int, Child<Cycle>>(5, changing: (_, _, _) => changing = true, name: "Value");
        ObservableProperty.RegisterComputed<Child<Cycle>>(["Value", "B"], "A");
        var model = new Child<Cycle>();
        model.Notify("Value");
        model.Names.Clear();
        ObservableProperty.RegisterComputed<Base<Cycle>>(["A"], "B");
        Assert.ThrowsExactly<InvalidOperationException>(() => model.Value = 10);
        Assert.IsFalse(changing);
        Assert.AreEqual(5, model.Value);
        Assert.HasCount(0, model.Names);
        model.Notify("Independent");
        CollectionAssert.AreEqual(new[] { "Independent" }, model.Names);
    }

    private sealed class Ordering;

    /// <summary>Checks stable reverse postorder for shared paths registered in different orders.</summary>
    [TestMethod]
    public void ReversePostorderIsStableAcrossRegistrationOrderAndOverlappingPaths()
    {
        ObservableProperty.RegisterComputed<Base<Ordering>>(["A", "B", "Value"], "C");
        ObservableProperty.RegisterComputed<Base<Ordering>>(["Value"], "B");
        ObservableProperty.RegisterComputed<Base<Ordering>>(["Value"], "A");
        var model = new Child<Ordering> { Value = 1 };
        CollectionAssert.AreEqual(new[] { "Value", "B", "A", "C" }, model.Names);
        model.Names.Clear();
        model.Value = 2;
        CollectionAssert.AreEqual(new[] { "Value", "B", "A", "C" }, model.Names);
    }

    private sealed class Concurrent;

    /// <summary>Checks that a late base registration affects the next dispatch without altering the current one.</summary>
    [TestMethod]
    public async Task InFlightNotificationKeepsItsPlanAndNextWriteSeesLateBaseRegistration()
    {
        ObservableProperty.RegisterComputed<Child<Concurrent>>(["A"], "B");
        using var started = new ManualResetEventSlim();
        using var resume = new ManualResetEventSlim();
        var timeout = TimeSpan.FromSeconds(15);
        var writer = Task.Run(() =>
        {
            var model = new Child<Concurrent>();
            void Pause(object? sender, PropertyChangedEventArgs args)
            {
                started.Set();
                Assert.IsTrue(resume.Wait(timeout));
            }
            model.PropertyChanged += Pause;
            model.Value = 1; // A cached miss must remain empty for this dispatch.
            model.PropertyChanged -= Pause;
            model.Value = 2;
            return model.Names;
        });

        try
        {
            Assert.IsTrue(started.Wait(timeout));
            ObservableProperty.RegisterComputed<Base<Concurrent>>(["Value"], "A");
            var other = new Child<Concurrent> { Value = 3 };
            CollectionAssert.AreEqual(new[] { "Value", "A", "B" }, other.Names);
        }
        finally
        {
            resume.Set();
        }
        CollectionAssert.AreEqual(new[] { "Value", "Value", "A", "B" }, await writer);
    }

    #endregion
}
