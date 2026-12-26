using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Substrate.Core.Tests.Properties;

/// <summary>Exercises collection subscription ownership, notification order and cleanup.</summary>
[TestClass]
public class ComputedCollectionTests
{
    #region Models

    private class Orders : SubstrateObject
    {
        public Orders(params string[] initial) => Items = new(initial);

        public ObservableCollection<string> Items { get; }

        public static readonly ComputedProperty HasItemsProperty =
            ObservableProperty.RegisterComputed<Orders>([nameof(Items), nameof(Items)]);
        public bool HasItems => Items.Count > 0;
    }

    private sealed class Dashboard : Orders
    {
        public ObservableCollection<string>? Other
        {
            get => Get<ObservableCollection<string>?>();
            set => Set(value);
        }

        public int Offset { get => Get<int>(); set => Set(value); }

        public static readonly ComputedProperty CountProperty =
            ObservableProperty.RegisterComputed<Dashboard>([nameof(Items), nameof(Other), nameof(Offset)]);
        public int Count => Items.Count + (Other?.Count ?? 0) + Offset;

        public static readonly ComputedProperty SummaryProperty =
            ObservableProperty.RegisterComputed<Dashboard>([nameof(HasItems), nameof(Count)]);
        public string Summary => $"{HasItems}: {Count}";
    }

    // Deliberately independent of ObservableCollection and its event implementation.
    private sealed class Source : INotifyCollectionChanged
    {
        private NotifyCollectionChangedEventHandler? handlers;
        public int Listeners => handlers?.GetInvocationList().Length ?? 0;
        public int Attachments { get; private set; }
        public event NotifyCollectionChangedEventHandler? CollectionChanged
        {
            add { handlers += value; Attachments++; }
            remove => handlers -= value;
        }

        public void Reset() => handlers?.Invoke(this, new(NotifyCollectionChangedAction.Reset));
    }

    private sealed class Switch : SubstrateObject
    {
        public INotifyCollectionChanged? Current
        {
            get => Get<INotifyCollectionChanged?>();
            set => Set(value);
        }

        public Source? Manual { get; set; }
        public void Notify(string name) => OnPropertyChanged(name);

        public static readonly ComputedProperty ReadyProperty =
            ObservableProperty.RegisterComputed<Switch>([nameof(Current), nameof(Manual)]);
        public bool Ready => Current != null || Manual != null;
    }

    private static List<string> Observe(SubstrateObject model)
    {
        var names = new List<string>();
        model.PropertyChanged += (_, e) => names.Add(e.PropertyName!);
        return names;
    }

    #endregion

    #region Notifications

    /// <summary>Checks add, remove, replace, move and reset even when a computed result stays unchanged.</summary>
    [TestMethod]
    public void GetterOnlyCollectionNotifiesOnAllFiveActionsEvenWhenTheResultIsEqual()
    {
        var model = new Orders("first", "second");
        var values = new List<bool>();
        model.PropertyChanged += (sender, args) =>
        {
            Assert.AreSame(model, sender);
            Assert.AreEqual(nameof(Orders.HasItems), args.PropertyName);
            values.Add(model.HasItems);
        };
        model.Items.Add("third");
        model.Items.RemoveAt(0);
        model.Items[0] = "replacement";
        model.Items.Move(0, 1);
        model.Items.Clear();
        CollectionAssert.AreEqual(new[] { true, true, true, true, false }, values);
        GC.KeepAlive(model);
    }

    /// <summary>Checks that each listener sees the updated state of its own instance.</summary>
    [TestMethod]
    public void InstancesAreIndependentAndListenersSeeCurrentValues()
    {
        var first = new Orders();
        var second = new Orders();
        var one = Observe(first);
        var two = Observe(second);
        Assert.IsFalse(first.HasItems);
        first.Items.Add("one");
        Assert.IsTrue(first.HasItems);
        CollectionAssert.AreEqual(new[] { "HasItems" }, one);
        Assert.IsEmpty(two);
        second.Items.Add("two");
        CollectionAssert.AreEqual(new[] { "HasItems" }, two);
        Assert.HasCount(1, one);
        GC.KeepAlive(first);
        GC.KeepAlive(second);
    }

    /// <summary>Checks dependency order across mixed scalar and collection paths in a derived model.</summary>
    [TestMethod]
    public void ScalarAndCollectionInputsShareInheritedDiamondAndChainOrdering()
    {
        var model = new Dashboard { Other = [] };
        var names = Observe(model);
        model.Items.Add("first");
        CollectionAssert.AreEqual(new[] { "HasItems", "Count", "Summary" }, names);
        names.Clear();
        model.Other.Add("second");
        model.Offset = 3;
        CollectionAssert.AreEqual(new[] { "Count", "Summary", "Offset", "Count", "Summary" }, names);
        Assert.AreEqual("True: 5", model.Summary);
    }

    /// <summary>Checks that clearing or reassigning the source never duplicates its handler.</summary>
    [TestMethod]
    public void NullReplacementAndRepeatedAssignmentsKeepOneLiveSubscription()
    {
        var model = new Switch();
        var names = Observe(model);
        Source? previous = null;
        for (int i = 0; i < 40; i++)
        {
            var current = new Source();
            model.Current = current;
            model.Current = current;
            previous?.Reset();
            if (previous != null)
                Assert.AreEqual(0, previous.Listeners);
            Assert.AreEqual(1, current.Listeners);
            current.Reset();
            CollectionAssert.AreEqual(new[] { "Current", "Ready", "Ready" }, names);
            previous = current;
            names.Clear();
        }
        model.Current = null;
        previous!.Reset();
        Assert.AreEqual(0, previous.Listeners);
        CollectionAssert.AreEqual(new[] { "Current", "Ready" }, names);
    }

    /// <summary>Checks subscription refresh after a manual or broadcast change.</summary>
    [TestMethod]
    public void CustomBackingFieldsAndBroadcastsRefreshObservationWithoutExtraNotifications()
    {
        var first = new Source();
        var second = new Source();
        var model = new Switch { Manual = first };
        var names = Observe(model);
        model.Manual = second;
        model.Notify(nameof(Switch.Manual));
        first.Reset();
        second.Reset();
        model.Manual = null;
        model.Notify("");
        second.Reset();
        CollectionAssert.AreEqual(new[] { "Manual", "Ready", "Ready", "" }, names);
        Assert.AreEqual(0, first.Listeners);
        Assert.AreEqual(0, second.Listeners);
    }

    /// <summary>Checks that a shared collection dispatches once per observing instance.</summary>
    [TestMethod]
    public void SharingAcrossPropertiesAndOwnersDispatchesOncePerOwner()
    {
        var shared = new Source();
        var first = new Switch { Current = shared, Manual = shared };
        var second = new Switch { Current = shared };
        var one = Observe(first);
        var two = Observe(second);
        Assert.AreEqual(2, shared.Listeners);
        shared.Reset();
        CollectionAssert.AreEqual(new[] { "Ready" }, one);
        CollectionAssert.AreEqual(new[] { "Ready" }, two);
        first.Current = null;
        one.Clear();
        shared.Reset();
        CollectionAssert.AreEqual(new[] { "Ready" }, one);
        Assert.HasCount(2, two);
        Assert.AreEqual(2, shared.Attachments);
        // The publisher is only a weak owner. Keep both models live even
        // when a parallel lifetime test forces a collection.
        GC.KeepAlive(first);
        GC.KeepAlive(second);
    }

    /// <summary>Checks that aliased dependencies split correctly when one reference changes.</summary>
    [TestMethod]
    public void AliasesUseACombinedPlanAndSeparateWhenOneSourceIsReplaced()
    {
        var model = new Dashboard();
        model.Other = model.Items;
        var names = Observe(model);
        model.Items.Add("shared");
        CollectionAssert.AreEqual(new[] { "HasItems", "Count", "Summary" }, names);
        Assert.AreEqual("True: 2", model.Summary);
        model.Other = [];
        names.Clear();
        model.Other.Add("independent");
        CollectionAssert.AreEqual(new[] { "Count", "Summary" }, names);
        GC.KeepAlive(model);
    }

    /// <summary>Checks that a nested replacement disconnects the old source before callbacks.</summary>
    [TestMethod]
    public void ReentrantReplacementDetachesBeforeSubscribersRun()
    {
        var first = new Source();
        var second = new Source();
        var model = new Switch { Current = first };
        var names = Observe(model);
        model.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName != "Current")
                return;
            first.Reset();
            second.Reset();
        };
        model.Current = second;
        CollectionAssert.AreEqual(new[] { "Current", "Ready", "Ready" }, names);
    }

    /// <summary>Checks that a pending invocation from an old source is ignored.</summary>
    [TestMethod]
    public void DetachedHandlerIgnoresAnEventAlreadyBeingDispatched()
    {
        var first = new Source();
        var second = new Source();
        var model = new Switch { Current = first };
        // The publisher captured both handlers before the first one replaced it.
        first.CollectionChanged += (_, _) => model.Current = second;
        var names = Observe(model);
        first.Reset();
        CollectionAssert.AreEqual(new[] { "Current", "Ready" }, names);
        names.Clear();
        second.Reset();
        CollectionAssert.AreEqual(new[] { "Ready" }, names);
        GC.KeepAlive(model);
    }

    private sealed class Row : SubstrateObject
    {
        public int Price { get => Get<int>(); set => Set(value); }
    }

    private sealed class Cart : SubstrateObject
    {
        public IList<Row> Items { get; } = new ObservableCollection<Row>();
        public static readonly ComputedProperty TotalProperty =
            ObservableProperty.RegisterComputed<Cart>([nameof(Items)]);
        public int Total => Items.Sum(row => row.Price);
    }

    /// <summary>Checks that interface-based observation tracks membership independently of item changes.</summary>
    [TestMethod]
    public void InterfaceTypedCollectionObservesMembershipOnly()
    {
        var model = new Cart();
        var names = Observe(model);
        var row = new Row { Price = 5 };
        model.Items.Add(row);
        row.Price = 10;
        Assert.AreEqual(10, model.Total);
        model.Items.Remove(row);
        CollectionAssert.AreEqual(new[] { "Total", "Total" }, names);
        GC.KeepAlive(model);
    }

    #endregion

    #region Registration and Dispatch

    private sealed class Measured : SubstrateObject
    {
        private readonly Source items = new();
        public int Reads { get; private set; }
        public Source Items { get { Reads++; return items; } }
        public int Scalar => throw new InvalidOperationException("Scalar getter was evaluated.");
        public static readonly ComputedProperty ReadyProperty =
            ObservableProperty.RegisterComputed<Measured>([nameof(Items), nameof(Scalar)]);
        public void Reset() => items.Reset();
    }

    /// <summary>Checks that collection dispatch uses the existing plan without reading properties.</summary>
    [TestMethod]
    public void MembershipEventsDoNotEvaluateSourceOrScalarGetters()
    {
        var model = new Measured();
        var names = Observe(model);
        Assert.AreEqual(1, model.Reads);
        for (int i = 0; i < 100; i++)
            model.Reset();
        Assert.HasCount(100, names);
        Assert.AreEqual(1, model.Reads);
    }

    private sealed class Late : SubstrateObject
    {
        public Source Items { get; } = new();
        public static readonly ComputedProperty FirstProperty =
            ObservableProperty.RegisterComputed<Late>([nameof(Items)]);
    }

    /// <summary>Checks that new dependencies take effect without replacing the subscription.</summary>
    [TestMethod]
    public void LateRegistrationInvalidatesThePlanWithoutReattaching()
    {
        var model = new Late();
        var names = Observe(model);
        model.Items.Reset();
        ObservableProperty.RegisterComputed<Late>(["First"], "Second");
        model.Items.Reset();
        CollectionAssert.AreEqual(new[] { "First", "First", "Second" }, names);
        Assert.AreEqual(1, model.Items.Attachments);
    }

    private sealed class Selection : SubstrateObject
    {
        public Source First { get; } = new();
        public Source Second { get; } = new();
        public bool UseSecond { get => Get<bool>(); set => Set(value); }
        public static readonly ComputedProperty SelectedProperty =
            ObservableProperty.RegisterComputed<Selection>([nameof(UseSecond)]);
        public Source Selected => UseSecond ? Second : First;
        public static readonly ComputedProperty ResultProperty =
            ObservableProperty.RegisterComputed<Selection>([nameof(Selected)]);
    }

    /// <summary>Checks that observation follows the collection chosen by a computed getter.</summary>
    [TestMethod]
    public void ComputedCollectionSourceFollowsItsSelection()
    {
        var model = new Selection();
        var names = Observe(model);
        model.First.Reset();
        model.UseSecond = true;
        model.First.Reset();
        model.Second.Reset();
        CollectionAssert.AreEqual(new[] { "Result", "UseSecond", "Selected", "Result", "Result" }, names);
        Assert.AreEqual(0, model.First.Listeners);
        Assert.AreEqual(1, model.Second.Listeners);
    }

    private sealed class Committed : SubstrateObject
    {
        public static readonly ObservableProperty<Source?> CurrentProperty =
            ObservableProperty.Register<Source?, Committed>(changed: (_, _, _) => throw new ApplicationException());
        public Source? Current { get => Get<Source?>(); set => Set(value); }
        public static readonly ComputedProperty ReadyProperty =
            ObservableProperty.RegisterComputed<Committed>([nameof(Current)]);
    }

    /// <summary>Checks subscription state when a post-commit callback fails.</summary>
    [TestMethod]
    public void ThrowingChangedCallbackLeavesTheCommittedPublisherObserved()
    {
        var model = new Committed();
        var names = Observe(model);
        var first = new Source();
        var second = new Source();
        Assert.ThrowsExactly<ApplicationException>(() => model.Current = first);
        Assert.ThrowsExactly<ApplicationException>(() => model.Current = second);
        Assert.IsEmpty(names);
        first.Reset();
        second.Reset();
        CollectionAssert.AreEqual(new[] { "Ready" }, names);
        GC.KeepAlive(model);
    }

    /// <summary>Checks that an exception during dispatch leaves later collection events usable.</summary>
    [TestMethod]
    public void ThrowingSubscriberStopsTheCurrentEventOnly()
    {
        var model = new Dashboard();
        var names = Observe(model);
        static void Fail(object? sender, PropertyChangedEventArgs args) => throw new ApplicationException();
        model.PropertyChanged += Fail;
        Assert.ThrowsExactly<ApplicationException>(() => model.Items.Add("first"));
        CollectionAssert.AreEqual(new[] { "HasItems" }, names);
        model.PropertyChanged -= Fail;
        model.Items.Clear();
        CollectionAssert.AreEqual(new[] { "HasItems", "HasItems", "Count", "Summary" }, names);
        GC.KeepAlive(model);
    }

    #endregion

    #region Lifetime

    private sealed class FailingSource : SubstrateObject
    {
        public Source First { get; } = new();
        public Source Second => throw new ApplicationException("unavailable");
        public static readonly ComputedProperty CountProperty =
            ObservableProperty.RegisterComputed<FailingSource>([nameof(First), nameof(Second)]);
    }

    /// <summary>Checks that setup failure releases every subscription already attached.</summary>
    [TestMethod]
    public void FailedInitialReadUnwindsEarlierSubscriptions()
    {
        var model = new FailingSource();
        Assert.ThrowsExactly<ApplicationException>(() => Observe(model));
        Assert.AreEqual(1, model.First.Attachments);
        Assert.AreEqual(0, model.First.Listeners);
    }

    /// <summary>Checks that observation lasts from the first subscription until the last removal.</summary>
    [TestMethod]
    public void FirstAndLastListenersControlTheSubscription()
    {
        var source = new Source();
        var model = new Switch { Current = source };
        Assert.AreEqual(0, source.Listeners);
        int calls = 0;
        void Handler(object? sender, PropertyChangedEventArgs e) => calls++;
        model.PropertyChanged += Handler;
        model.PropertyChanged += Handler;
        source.Reset();
        Assert.AreEqual(2, calls);
        Assert.AreEqual(1, source.Attachments);
        model.PropertyChanged -= Handler;
        Assert.AreEqual(1, source.Listeners);
        model.PropertyChanged -= Handler;
        Assert.AreEqual(0, source.Listeners);
        model.PropertyChanged += Handler;
        source.Reset();
        Assert.AreEqual(3, calls);
        GC.KeepAlive(model);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference SubscribeAndRelease(Source source)
    {
        var model = new Switch { Current = source };
        Observe(model);
        Assert.AreEqual(1, source.Listeners);
        return new(model);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference ReplaceAndRelease(Switch model)
    {
        var source = new Source();
        model.Current = source;
        model.Current = new Source();
        return new(source);
    }

    /// <summary>Checks that a surviving collection can release dead listeners without retaining the model.</summary>
    [TestMethod]
    public void LongLivedPublisherDoesNotRootItsOwnerAndPrunesDeadSubscriptions()
    {
        var source = new Source();
        var owner = SubscribeAndRelease(source);
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        Assert.IsFalse(owner.IsAlive);
        source.Reset();
        Assert.AreEqual(0, source.Listeners);
    }

    /// <summary>Checks that a live model releases a replaced collection.</summary>
    [TestMethod]
    public void ReplacedPublisherCanBeCollectedWithOwnerStillAlive()
    {
        var model = new Switch();
        Observe(model);
        var old = ReplaceAndRelease(model);
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        Assert.IsFalse(old.IsAlive);
        GC.KeepAlive(model);
    }

    #endregion
}
