namespace Substrate.Core.Tests.Models;

/// <summary>Models a chain of computed names with two independent inputs.</summary>
public class Customer : SubstrateObject
{
    /// <summary>Gets or sets the first part of the full name.</summary>
    public string FirstName
    {
        get => Get<string>();
        set => Set(value);
    }

    /// <summary>Gets or sets the last part of the full name.</summary>
    public string LastName
    {
        get => Get<string>();
        set => Set(value);
    }

    /// <summary>Gets or sets the company displayed alongside the full name.</summary>
    public string Company
    {
        get => Get<string>();
        set => Set(value);
    }

    /// <summary>Tracks changes to either name component.</summary>
    public static readonly ComputedProperty FullNameProperty =
        ObservableProperty.RegisterComputed<Customer>(
            notifyOn:
            [
                nameof(FirstName),
                nameof(LastName)
            ]);

    /// <summary>Combines the first and last names.</summary>
    public string FullName => $"{FirstName} {LastName}";

    /// <summary>Tracks changes to the computed full name and company.</summary>
    public static readonly ComputedProperty DisplayNameProperty =
        ObservableProperty.RegisterComputed<Customer>(
            notifyOn:
            [
                nameof(FullName),
                nameof(Company)
            ]);

    /// <summary>Formats the full name and company for display.</summary>
    public string DisplayName => $"{FullName} ({Company})";
}
