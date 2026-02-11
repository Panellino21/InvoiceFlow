namespace InvoiceFlow.Domain.Entities;

public class InvoiceApproval
{
    public Guid Id { get; private set; }
    public Guid InvoiceId { get; private set; }
    public string ApproverUserId { get; private set; } = string.Empty;
    public ApprovalAction Action { get; private set; }
    public string? Comments { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private InvoiceApproval() { }

    public static InvoiceApproval Create(
        Guid invoiceId,
        string approverUserId,
        ApprovalAction action,
        string? comments = null)
    {
        return new InvoiceApproval
        {
            Id = Guid.NewGuid(),
            InvoiceId = invoiceId,
            ApproverUserId = approverUserId,
            Action = action,
            Comments = comments,
            CreatedAt = DateTime.UtcNow
        };
    }
}

public enum ApprovalAction
{
    Approved = 1,
    Rejected = 2
}
