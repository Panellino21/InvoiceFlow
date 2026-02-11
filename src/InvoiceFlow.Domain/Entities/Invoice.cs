namespace InvoiceFlow.Domain.Entities;

public class Invoice
{
    public Guid Id { get; private set; }
    public string InvoiceNumber { get; private set; } = string.Empty;
    public DateTime IssueDate { get; private set; }
    public DateTime DueDate { get; private set; }
    public Guid CustomerId { get; private set; }
    public Customer Customer { get; private set; } = null!;
    public decimal Subtotal { get; private set; }
    public decimal TaxAmount { get; private set; }
    public decimal TotalAmount { get; private set; }
    public InvoiceStatus Status { get; private set; }
    public string? Notes { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public string CreatedBy { get; private set; } = string.Empty;
    public string? ApprovedBy { get; private set; }
    public DateTime? ApprovedAt { get; private set; }
    
    private readonly List<InvoiceItem> _items = new();
    public IReadOnlyCollection<InvoiceItem> Items => _items.AsReadOnly();
    
    private readonly List<InvoiceApproval> _approvals = new();
    public IReadOnlyCollection<InvoiceApproval> Approvals => _approvals.AsReadOnly();

    private Invoice() { }

    public static Invoice Create(
        string invoiceNumber,
        Guid customerId,
        DateTime issueDate,
        DateTime dueDate,
        string createdBy,
        string? notes = null)
    {
        if (string.IsNullOrWhiteSpace(invoiceNumber))
            throw new ArgumentException("Invoice number is required", nameof(invoiceNumber));
            
        if (dueDate < issueDate)
            throw new ArgumentException("Due date cannot be before issue date", nameof(dueDate));

        return new Invoice
        {
            Id = Guid.NewGuid(),
            InvoiceNumber = invoiceNumber,
            CustomerId = customerId,
            IssueDate = issueDate,
            DueDate = dueDate,
            Status = InvoiceStatus.Draft,
            Notes = notes,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = createdBy,
            Subtotal = 0,
            TaxAmount = 0,
            TotalAmount = 0
        };
    }

    public void AddItem(string description, int quantity, decimal unitPrice, decimal taxRate = 0.22m)
    {
        if (Status != InvoiceStatus.Draft)
            throw new InvalidOperationException("Cannot modify a non-draft invoice");

        var item = InvoiceItem.Create(Id, description, quantity, unitPrice, taxRate);
        _items.Add(item);
        RecalculateTotals();
    }

    public void RemoveItem(Guid itemId)
    {
        if (Status != InvoiceStatus.Draft)
            throw new InvalidOperationException("Cannot modify a non-draft invoice");

        var item = _items.FirstOrDefault(i => i.Id == itemId);
        if (item != null)
        {
            _items.Remove(item);
            RecalculateTotals();
        }
    }

    public void Submit()
    {
        if (Status != InvoiceStatus.Draft)
            throw new InvalidOperationException("Only draft invoices can be submitted");
            
        if (!_items.Any())
            throw new InvalidOperationException("Invoice must have at least one item");

        Status = InvoiceStatus.PendingApproval;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Approve(string approvedBy, string? comments = null)
    {
        if (Status != InvoiceStatus.PendingApproval)
            throw new InvalidOperationException("Only pending invoices can be approved");

        var approval = InvoiceApproval.Create(Id, approvedBy, ApprovalAction.Approved, comments);
        _approvals.Add(approval);
        
        Status = InvoiceStatus.Approved;
        ApprovedBy = approvedBy;
        ApprovedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Reject(string rejectedBy, string reason)
    {
        if (Status != InvoiceStatus.PendingApproval)
            throw new InvalidOperationException("Only pending invoices can be rejected");

        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Rejection reason is required", nameof(reason));

        var approval = InvoiceApproval.Create(Id, rejectedBy, ApprovalAction.Rejected, reason);
        _approvals.Add(approval);
        
        Status = InvoiceStatus.Rejected;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkAsPaid()
    {
        if (Status != InvoiceStatus.Approved)
            throw new InvalidOperationException("Only approved invoices can be marked as paid");

        Status = InvoiceStatus.Paid;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Cancel(string reason)
    {
        if (Status == InvoiceStatus.Paid)
            throw new InvalidOperationException("Cannot cancel a paid invoice");

        Status = InvoiceStatus.Cancelled;
        Notes = $"{Notes}\n[CANCELLED]: {reason}";
        UpdatedAt = DateTime.UtcNow;
    }

    private void RecalculateTotals()
    {
        Subtotal = _items.Sum(i => i.Subtotal);
        TaxAmount = _items.Sum(i => i.TaxAmount);
        TotalAmount = Subtotal + TaxAmount;
        UpdatedAt = DateTime.UtcNow;
    }
}

public enum InvoiceStatus
{
    Draft = 0,
    PendingApproval = 1,
    Approved = 2,
    Rejected = 3,
    Paid = 4,
    Cancelled = 5
}
