using System.ComponentModel;
using Substrate.Core.Tests.Models;

namespace Substrate.Core.Tests.Properties;

/// <summary>Exercises callback order, validation and nested property writes.</summary>
[TestClass]
public class ComputedNotificationTests
{
    private sealed class Model : SubstrateObject
    {
        public List<string> Log { get; } = [];
        public string? FailAt { get; set; }

        public static readonly ObservableProperty<int> AmountProperty =
            ObservableProperty.Register<int, Model>(2,
                validate: value => value >= 0,
                coerce: (model, value) =>
                {
                    model.Record($"coerce {value}");
                    return value == 99 ? -1 : Math.Min(value, 10);
                },
                changing: (model, old, value) => model.Record($"changing {model.Amount} to {value}"),
                changed: (model, old, value) => model.Record($"changed {old} to {model.Amount}"));

        public int Amount { get => Get<int>(); set => Set(value); }
        public int Offset { get => Get<int>(); set => Set(value); }
        public bool Write(int value) => Set(value, nameof(Amount));

        public static readonly ComputedProperty TotalProperty =
            ObservableProperty.RegisterComputed<Model>([nameof(Amount), nameof(Offset)]);
        public int Total => Amount + Offset;

        public static readonly ComputedProperty PositiveProperty =
            ObservableProperty.RegisterComputed<Model>([nameof(Total)]);
        public bool Positive => Total > 0;

        public Model() => PropertyChanged += (_, e) => Record(e.PropertyName!);

        private void Record(string step)
        {
            Log.Add(step);
            if (step == FailAt)
                throw new ApplicationException(step);
        }
    }

    /// <summary>Checks validation on both sides of coercion before the changing callback runs.</summary>
    [TestMethod]
    public void ProposedAndCoercedValuesAreValidatedBeforeChanging()
    {
        var model = new Model();
        Assert.ThrowsExactly<ArgumentException>(() => model.Amount = -1);
        Assert.HasCount(0, model.Log);
        Assert.ThrowsExactly<ArgumentException>(() => model.Amount = 99);
        CollectionAssert.AreEqual(new[] { "coerce 99" }, model.Log);
        Assert.AreEqual(2, model.Amount);
    }

    /// <summary>Checks equality after coercion and propagation to potentially affected dependants.</summary>
    [TestMethod]
    public void EffectiveValueControlsEqualityAndPotentialChangeStillNotifies()
    {
        var model = new Model();
        Assert.IsTrue(model.Positive);
        Assert.IsTrue(model.Write(11));
        Assert.IsTrue(model.Positive);
        Assert.AreEqual(10, model.Total);
        Assert.IsFalse(model.Write(12));
        CollectionAssert.AreEqual(new[]
        {
            "coerce 11", "changing 2 to 10", "changed 2 to 10",
            "Amount", "Total", "Positive", "coerce 12"
        }, model.Log);
    }

    /// <summary>Checks the committed value and callback count at each failure point.</summary>
    [TestMethod]
    [DataRow("coerce 3", 2, 1)]
    [DataRow("changing 2 to 3", 2, 2)]
    [DataRow("changed 2 to 3", 3, 3)]
    [DataRow("Amount", 3, 4)]
    [DataRow("Total", 3, 5)]
    public void ExceptionsStopDispatchAtThePointOfFailure(string failAt, int stored, int steps)
    {
        var model = new Model { FailAt = failAt };
        var error = Assert.ThrowsExactly<ApplicationException>(() => model.Amount = 3);
        Assert.AreEqual(failAt, error.Message);
        Assert.AreEqual(stored, model.Amount);
        Assert.HasCount(steps, model.Log);
        model.FailAt = null;
        model.Amount = 4;
        Assert.AreEqual("Positive", model.Log.Last());
    }

    /// <summary>Checks that nested dispatch finishes first and outer dispatch sees subscription changes.</summary>
    [TestMethod]
    public void NestedWriteCompletesBeforeOuterDependantsAndUsesCurrentSubscribers()
    {
        var model = new Model();
        void Nested(object? sender, PropertyChangedEventArgs args)
        {
            Assert.AreEqual("Amount", args.PropertyName);
            model.PropertyChanged -= Nested;
            model.PropertyChanged += (_, e) => model.Log.Add($"{e.PropertyName} sees {model.Total}");
            model.Offset = 5;
        }
        model.PropertyChanged += Nested;
        model.Amount = 3;
        CollectionAssert.AreEqual(new[]
        {
            "coerce 3", "changing 2 to 3", "changed 2 to 3", "Amount",
            "Offset", "Offset sees 8", "Total", "Total sees 8", "Positive", "Positive sees 8",
            "Total", "Total sees 8", "Positive", "Positive sees 8"
        }, model.Log);
    }

    /// <summary>Checks that listener reads reflect each source update immediately.</summary>
    [TestMethod]
    public void SubscribersReadCurrentComputedValuesForEachSource()
    {
        var customer = new Customer { FirstName = "Ada", LastName = "Lovelace", Company = "London" };
        var observed = new List<string>();
        customer.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(Customer.FullName))
                observed.Add(customer.FullName);
            if (e.PropertyName == nameof(Customer.DisplayName))
                observed.Add(customer.DisplayName);
        };
        customer.LastName = "Byron";
        customer.Company = "UK";
        CollectionAssert.AreEqual(new[] { "Ada Byron", "Ada Byron (London)", "Ada Byron (UK)" }, observed);
    }
}
