namespace InvoiceFlow.Domain.Entities;

public class InvoiceItem
{
    public Guid Id { get; private set; }
    public Guid InvoiceId { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal TaxRate { get; private set; }
    public decimal Subtotal { get; private set; }
    public decimal TaxAmount { get; private set; }
    public decimal Total { get; private set; }

    private InvoiceItem() { }

    public static InvoiceItem Create(
        Guid invoiceId,
        string description,
        int quantity,
        decimal unitPrice,
        decimal taxRate = 0.22m)
    {
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description is required", nameof(description));
            
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero", nameof(quantity));
            
        if (unitPrice < 0)
            throw new ArgumentException("Unit price cannot be negative", nameof(unitPrice));

        var subtotal = quantity * unitPrice;
        var taxAmount = subtotal * taxRate;

        return new InvoiceItem
        {
            Id = Guid.NewGuid(),
            InvoiceId = invoiceId,
            Description = description,
            Quantity = quantity,
            UnitPrice = unitPrice,
            TaxRate = taxRate,
            Subtotal = subtotal,
            TaxAmount = taxAmount,
            Total = subtotal + taxAmount
        };
    }

    public void Update(string description, int quantity, decimal unitPrice, decimal taxRate)
    {
        Description = description;
        Quantity = quantity;
        UnitPrice = unitPrice;
        TaxRate = taxRate;
        
        Subtotal = quantity * unitPrice;
        TaxAmount = Subtotal * taxRate;
        Total = Subtotal + TaxAmount;
    }
}
