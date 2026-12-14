namespace Substrate.Core.Tests.Models;

public class Customer : SubstrateObject
{
    public string FirstName
    {
        get => Get<string>();
        set => Set(value);
    }

    public string LastName
    {
        get => Get<string>();
        set => Set(value);
    }

    public string Company
    {
        get => Get<string>();
        set => Set(value);
    }

    public static readonly ComputedProperty FullNameProperty =
        ObservableProperty.RegisterComputed<Customer>(
            notifyOn:
            [
                nameof(FirstName),
                nameof(LastName)
            ]);

    public string FullName => $"{FirstName} {LastName}";

    public static readonly ComputedProperty DisplayNameProperty =
        ObservableProperty.RegisterComputed<Customer>(
            notifyOn:
            [
                nameof(FullName),
                nameof(Company)
            ]);

    public string DisplayName => $"{FullName} ({Company})";
}
