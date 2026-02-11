namespace InvoiceFlow.Domain.Entities;

public class Customer
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string? Phone { get; private set; }
    public string VatNumber { get; private set; } = string.Empty;
    public string FiscalCode { get; private set; } = string.Empty;
    public Address BillingAddress { get; private set; } = null!;
    public Address? ShippingAddress { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private readonly List<Invoice> _invoices = new();
    public IReadOnlyCollection<Invoice> Invoices => _invoices.AsReadOnly();

    private Customer() { }

    public static Customer Create(
        string name,
        string email,
        string vatNumber,
        string fiscalCode,
        Address billingAddress,
        string? phone = null,
        Address? shippingAddress = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required", nameof(name));
            
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email is required", nameof(email));
            
        if (string.IsNullOrWhiteSpace(vatNumber))
            throw new ArgumentException("VAT number is required", nameof(vatNumber));

        return new Customer
        {
            Id = Guid.NewGuid(),
            Name = name,
            Email = email,
            Phone = phone,
            VatNumber = vatNumber,
            FiscalCode = fiscalCode,
            BillingAddress = billingAddress,
            ShippingAddress = shippingAddress,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Update(string name, string email, string? phone, Address billingAddress, Address? shippingAddress)
    {
        Name = name;
        Email = email;
        Phone = phone;
        BillingAddress = billingAddress;
        ShippingAddress = shippingAddress;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }
}

public class Address
{
    public string Street { get; private set; } = string.Empty;
    public string City { get; private set; } = string.Empty;
    public string Province { get; private set; } = string.Empty;
    public string PostalCode { get; private set; } = string.Empty;
    public string Country { get; private set; } = "IT";

    private Address() { }

    public static Address Create(string street, string city, string province, string postalCode, string country = "IT")
    {
        return new Address
        {
            Street = street,
            City = city,
            Province = province,
            PostalCode = postalCode,
            Country = country
        };
    }

    public override string ToString()
    {
        return $"{Street}, {PostalCode} {City} ({Province}), {Country}";
    }
}
