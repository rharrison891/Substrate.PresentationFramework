using Substrate.Core.Services;
using Substrate.PresentationFramework.Controls;

namespace KittenConsumer.ViewModels
{
    public partial class CustomersViewModel : SubstrateViewModel { }
}

namespace KittenConsumer.Views
{
    public partial class CustomersView : SubstrateUserControl
    {
        public CustomersView() => InitializeComponent();

        [STAThread]
        public static int Main()
        {
            try { Verify(); return 0; }
            catch (Exception error) { Console.Error.WriteLine(error); return 1; }
        }

        private static void Verify()
        {
            var app = new System.Windows.Application();
            var model = new ViewModels.CustomersViewModel { FirstName = "Ada", NativeName = "Ada" };
            var customer = new ViewModels.CustomersViewModel.CustomerType
            {
                Email = "customer@example.org", NativeEmail = "customer@example.org", City = "York", Phone = "123"
            };
            customer.Addresses.Add(new() { Town = "York", Postcode = "YO1", NativePostcode = "YO1" });
            customer.SelectedAddress = customer.Addresses[0];
            model.Customers.Add(customer);
            model.SelectedCustomer = customer;
            var view = new CustomersView { DataContext = model };
            view.Dispatcher.Invoke(() => { }, System.Windows.Threading.DispatcherPriority.ContextIdle);
            view.Measure(new System.Windows.Size(400, 500));
            view.Arrange(new System.Windows.Rect(0, 0, 400, 500));
            if (view.Editor.Text != customer.Email || view.Address.Text != "YO1")
                throw new InvalidOperationException($"Initial binding failed. Editor={view.Editor.Text}, address={view.Address.Text}, customer={model.SelectedCustomer}, selected={customer.SelectedAddress}");
            customer.Addresses.Add(new() { Postcode = "YO2" });
            customer.SelectedAddress = customer.Addresses[1];
            customer.Email = "updated@example.org";
            if (view.Editor.Text != customer.Email || view.Address.Text != "YO2")
                throw new InvalidOperationException("Generated property update failed.");
            Console.WriteLine("PASS Kitten generated customer and address contexts");
            app.Shutdown();
        }
    }
}
