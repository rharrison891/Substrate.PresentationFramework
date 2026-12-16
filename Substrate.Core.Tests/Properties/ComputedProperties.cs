using Substrate.Core.Tests.Models;

namespace Substrate.Core.Tests.Properties;

[TestClass]
public class ComputedPropertyTests
{
    private class TestModel : SubstrateObject
    {
        public T Read<T>(string name)
            => Get<T>(name);

        public bool Write<T>(string name, T value)
            => Set(value, name);

        public void Notify(string name)
            => OnPropertyChanged(name);
    }

    private sealed class TestModel<T> : TestModel;

    private static List<string> CollectNotifications(SubstrateObject model)
    {
        var notifications = new List<string>();

        model.PropertyChanged += (_, e) =>
            notifications.Add(e.PropertyName!);

        return notifications;
    }

    [TestMethod]
    public void ComputedProperty_TransitiveDependencies()
    {
        var customer = new Customer();
        var notifications = new List<string>();

        customer.PropertyChanged += (_, e) =>
            notifications.Add(e.PropertyName!);

        customer.FirstName = "Richard";

        CollectionAssert.AreEqual(
            new[]
            {
                nameof(Customer.FirstName),
                nameof(Customer.FullName),
                nameof(Customer.DisplayName)
            },
            notifications);
    }

    [TestMethod]
    public void ComputedProperty_UnchangedValueDoesNotNotify()
    {
        var customer = new Customer
        {
            FirstName = "Richard"
        };

        var notifications = new List<string>();

        customer.PropertyChanged += (_, e) =>
            notifications.Add(e.PropertyName!);

        customer.FirstName = "Richard";

        Assert.AreEqual(0, notifications.Count);
    }

    //Diamond Test
    private sealed class DiamondTest;

    [TestMethod]
    public void ComputedProperty_DiamondDependency()
    {
        ObservableProperty.RegisterComputed<TestModel<DiamondTest>>(
            ["A"], name: "B");

        ObservableProperty.RegisterComputed<TestModel<DiamondTest>>(
            ["A"], name: "C");

        ObservableProperty.RegisterComputed<TestModel<DiamondTest>>(
            ["B", "C"], name: "D");

        var model = new TestModel<DiamondTest>();
        var notifications = new List<string>();

        model.PropertyChanged += (_, e) =>
            notifications.Add(e.PropertyName!);

        model.Write("A", 10);

        Assert.HasCount(4, notifications);

        CollectionAssert.AreEquivalent(
            new[] { "A", "B", "C", "D" },
            notifications);

        Assert.AreEqual("A", notifications.First());
        Assert.AreEqual("D", notifications.Last());
    }

    private sealed class MultipleSourcesTest;

    [TestMethod]
    public void ComputedProperty_MultipleSources()
    {
        ObservableProperty.RegisterComputed<TestModel<MultipleSourcesTest>>(
            ["A", "B"], name: "C");

        var model = new TestModel<MultipleSourcesTest>();
        var notifications = CollectNotifications(model);

        model.Write("A", 10);

        CollectionAssert.AreEqual(
            new[] { "A", "C" },
            notifications);

        notifications.Clear();

        model.Write("B", 20);

        CollectionAssert.AreEqual(
            new[] { "B", "C" },
            notifications);
    }

    private sealed class UnrelatedPropertyTest;

    [TestMethod]
    public void ComputedProperty_UnrelatedPropertyDoesNotNotify()
    {
        ObservableProperty.RegisterComputed<TestModel<UnrelatedPropertyTest>>(
            ["A"], name: "B");

        var model = new TestModel<UnrelatedPropertyTest>();
        var notifications = CollectNotifications(model);

        model.Write("C", 10);

        CollectionAssert.AreEqual(
            new[] { "C" },
            notifications);
    }

    private sealed class InstanceIsolationTest;

    [TestMethod]
    public void ComputedProperty_InstanceIsolation()
    {
        ObservableProperty.RegisterComputed<TestModel<InstanceIsolationTest>>(
            ["A"], name: "B");

        var first = new TestModel<InstanceIsolationTest>();
        var second = new TestModel<InstanceIsolationTest>();

        var firstNotifications = CollectNotifications(first);
        var secondNotifications = CollectNotifications(second);

        first.Write("A", 10);

        CollectionAssert.AreEqual(
            new[] { "A", "B" },
            firstNotifications);

        Assert.HasCount(0, secondNotifications);
        Assert.AreEqual(0, second.Read<int>("A"));
    }

    private class InheritanceBaseModel : TestModel;

    private sealed class InheritanceDerivedModel
        : InheritanceBaseModel;

    [TestMethod]
    public void ComputedProperty_InheritedDependencies()
    {
        ObservableProperty.RegisterComputed<InheritanceBaseModel>(
            ["A"], name: "B");

        ObservableProperty.RegisterComputed<InheritanceDerivedModel>(
            ["B"], name: "C");

        var model = new InheritanceDerivedModel();
        var notifications = CollectNotifications(model);

        model.Write("A", 10);

        CollectionAssert.AreEqual(
            new[] { "A", "B", "C" },
            notifications);
    }

    private sealed class ManualNotificationTest;

    [TestMethod]
    public void ComputedProperty_ManualNotification()
    {
        ObservableProperty.RegisterComputed<TestModel<ManualNotificationTest>>(
            ["A"], name: "B");

        ObservableProperty.RegisterComputed<TestModel<ManualNotificationTest>>(
            ["B"], name: "C");

        var model = new TestModel<ManualNotificationTest>();
        var notifications = CollectNotifications(model);

        model.Notify("A");

        CollectionAssert.AreEqual(
            new[] { "A", "B", "C" },
            notifications);
    }

    private sealed class CircularDependencyTest;

    [TestMethod]
    public void ComputedProperty_CircularDependencyDetected()
    {
        ObservableProperty.RegisterComputed<TestModel<CircularDependencyTest>>(
            ["A"], name: "B");

        ObservableProperty.RegisterComputed<TestModel<CircularDependencyTest>>(
            ["B"], name: "A");

        var model = new TestModel<CircularDependencyTest>();
        var notifications = CollectNotifications(model);

        Assert.ThrowsExactly<InvalidOperationException>(
            () => model.Notify("A"));

        Assert.HasCount(0, notifications);
    }

    private sealed class SelfReferenceTest;

    [TestMethod]
    public void ComputedProperty_SelfReferenceRejected()
    {
        Assert.ThrowsExactly<ArgumentException>(() =>
            ObservableProperty.RegisterComputed<TestModel<SelfReferenceTest>>(
                ["A"], name: "A"));
    }

    private sealed class CacheInvalidationTest;

    [TestMethod]
    public void ComputedProperty_CacheInvalidation()
    {
        ObservableProperty.RegisterComputed<TestModel<CacheInvalidationTest>>(
            ["A"], name: "B");

        var model = new TestModel<CacheInvalidationTest>();
        var notifications = CollectNotifications(model);

        model.Write("A", 10);

        CollectionAssert.AreEqual(
            new[] { "A", "B" },
            notifications);

        notifications.Clear();

        ObservableProperty.RegisterComputed<TestModel<CacheInvalidationTest>>(
            ["B"], name: "C");

        model.Write("A", 20);

        CollectionAssert.AreEqual(
            new[] { "A", "B", "C" },
            notifications);
    }

    private sealed class DuplicateRegistrationTest;

    [TestMethod]
    public void ComputedProperty_DuplicateRegistrationRejected()
    {
        ObservableProperty.RegisterComputed<TestModel<DuplicateRegistrationTest>>(
            ["A"], name: "B");

        Assert.ThrowsExactly<ArgumentException>(() =>
            ObservableProperty.RegisterComputed<TestModel<DuplicateRegistrationTest>>(
                ["C"], name: "B"));
    }

    private sealed class CircularValueTest;

    [TestMethod]
    public void ComputedProperty_CircularDependencyPreservesValue()
    {
        ObservableProperty.RegisterComputed<TestModel<CircularValueTest>>(
            ["A"], name: "B");

        ObservableProperty.RegisterComputed<TestModel<CircularValueTest>>(
            ["B"], name: "A");

        var model = new TestModel<CircularValueTest>();
        var notifications = CollectNotifications(model);

        Assert.ThrowsExactly<InvalidOperationException>(
            () => model.Write("A", 10));

        Assert.AreEqual(0, model.Read<int>("A"));
        Assert.HasCount(0, notifications);
    }

    private sealed class RegistrationConflictTest;

    [TestMethod]
    public void ComputedProperty_StoredPropertyConflict()
    {
        ObservableProperty.Register<int,
            TestModel<RegistrationConflictTest>>(name: "A");

        Assert.ThrowsExactly<ArgumentException>(() =>
            ObservableProperty.RegisterComputed<
                TestModel<RegistrationConflictTest>>(
                    ["B"], name: "A"));
    }

    private sealed class ReverseRegistrationConflictTest;

    [TestMethod]
    public void ComputedProperty_ReverseStoredPropertyConflict()
    {
        ObservableProperty.RegisterComputed<
            TestModel<ReverseRegistrationConflictTest>>(
                ["B"], name: "A");

        Assert.ThrowsExactly<ArgumentException>(() =>
            ObservableProperty.Register<int,
                TestModel<ReverseRegistrationConflictTest>>(
                    name: "A"));
    }

    private sealed class ConcurrentRegistrationTest;

    [TestMethod]
    public async Task ComputedProperty_ConcurrentRegistration()
    {
        const int count = 100;

        var tasks = Enumerable.Range(0, count)
            .Select(index => Task.Run(() =>
            {
                ObservableProperty.RegisterComputed<
                    TestModel<ConcurrentRegistrationTest>>(
                        ["Source"],
                        name: $"Dependent{index}");
            }));

        await Task.WhenAll(tasks);

        var model = new TestModel<ConcurrentRegistrationTest>();
        var notifications = CollectNotifications(model);

        model.Write("Source", 10);

        Assert.HasCount(count + 1, notifications);

        Assert.AreEqual("Source", notifications.First());

        for (var i = 0; i < count; i++)
        {
            CollectionAssert.Contains(
                notifications,
                $"Dependent{i}");
        }

        Assert.AreEqual(
            notifications.Count,
            notifications.Distinct().Count());
    }

    private sealed class ConcurrentResolutionTest;

    [TestMethod]
    public async Task ComputedProperty_ConcurrentResolution()
    {
        const int count = 100;

        ObservableProperty.RegisterComputed<
            TestModel<ConcurrentResolutionTest>>(
                ["Source"], name: "Initial");

        var registrationTask = Task.Run(() =>
        {
            for (var i = 0; i < count; i++)
            {
                ObservableProperty.RegisterComputed<
                    TestModel<ConcurrentResolutionTest>>(
                        ["Source"],
                        name: $"Dependent{i}");
            }
        });

        var resolutionTasks = Enumerable.Range(0, 4)
            .Select(_ => Task.Run(() =>
            {
                var model =
                    new TestModel<ConcurrentResolutionTest>();

                for (var i = 0; i < 500; i++)
                {
                    model.Write("Source", i);
                }
            }))
            .ToArray();

        await Task.WhenAll(
            resolutionTasks.Append(registrationTask));

        var finalModel =
            new TestModel<ConcurrentResolutionTest>();

        var notifications = CollectNotifications(finalModel);

        finalModel.Write("Source", 1000);

        Assert.HasCount(count + 2, notifications);

        CollectionAssert.Contains(notifications, "Initial");

        for (var i = 0; i < count; i++)
        {
            CollectionAssert.Contains(
                notifications,
                $"Dependent{i}");
        }

        Assert.AreEqual(
            notifications.Count,
            notifications.Distinct().Count());
    }

    private sealed class CallbackModel : SubstrateObject
    {
        public List<string> Events { get; } = new();

        public static readonly ObservableProperty<int> ValueProperty =
            ObservableProperty.Register<int, CallbackModel>(
                changing: (owner, oldValue, newValue) =>
                    owner.Events.Add("Changing"),

                changed: (owner, oldValue, newValue) =>
                    owner.Events.Add("Changed"));

        public static readonly ComputedProperty DoubleValueProperty =
            ObservableProperty.RegisterComputed<CallbackModel>(
                [nameof(Value)]);

        public int Value
        {
            get => Get<int>();
            set => Set(value);
        }

        public int DoubleValue => Value * 2;
    }

    [TestMethod]
    public void ComputedProperty_PreservesCallbackOrder()
    {
        var model = new CallbackModel();

        model.PropertyChanged += (_, e) =>
            model.Events.Add(e.PropertyName!);

        model.Value = 10;

        CollectionAssert.AreEqual(
            new[]
            {
            "Changing",
            "Changed",
            "Value",
            "DoubleValue"
            },
            model.Events);

        Assert.AreEqual(20, model.DoubleValue);
    }

    private sealed class StaticRegistrationModel
        : SubstrateObject
    {
        public static readonly ComputedProperty DoubleValueProperty =
            ObservableProperty.RegisterComputed<
                StaticRegistrationModel>(
                    [nameof(Value)]);

        public int Value
        {
            get => Get<int>();
            set => Set(value);
        }

        public int DoubleValue => Value * 2;
    }

    [TestMethod]
    public void ComputedProperty_StaticRegistration()
    {
        var model = new StaticRegistrationModel();
        var notifications = CollectNotifications(model);

        model.Value = 25;

        CollectionAssert.AreEqual(
            new[] { "Value", "DoubleValue" },
            notifications);

        Assert.AreEqual(50, model.DoubleValue);
    }


}