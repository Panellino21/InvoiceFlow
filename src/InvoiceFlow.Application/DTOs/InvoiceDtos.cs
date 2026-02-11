using InvoiceFlow.Domain.Entities;

namespace InvoiceFlow.Application.DTOs;

public record InvoiceDto(
    Guid Id,
    string InvoiceNumber,
    DateTime IssueDate,
    DateTime DueDate,
    Guid CustomerId,
    string CustomerName,
    decimal Subtotal,
    decimal TaxAmount,
    decimal TotalAmount,
    string Status,
    string? Notes,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    string CreatedBy,
    string? ApprovedBy,
    DateTime? ApprovedAt,
    List<InvoiceItemDto> Items
);

public record InvoiceItemDto(
    Guid Id,
    string Description,
    int Quantity,
    decimal UnitPrice,
    decimal TaxRate,
    decimal Subtotal,
    decimal TaxAmount,
    decimal Total
);

public record InvoiceListDto(
    Guid Id,
    string InvoiceNumber,
    DateTime IssueDate,
    DateTime DueDate,
    string CustomerName,
    decimal TotalAmount,
    string Status,
    DateTime CreatedAt
);

public record CreateInvoiceDto(
    Guid CustomerId,
    DateTime IssueDate,
    DateTime DueDate,
    string? Notes,
    List<CreateInvoiceItemDto> Items
);

public record CreateInvoiceItemDto(
    string Description,
    int Quantity,
    decimal UnitPrice,
    decimal TaxRate = 0.22m
);

public record UpdateInvoiceDto(
    DateTime IssueDate,
    DateTime DueDate,
    string? Notes
);

public static class InvoiceMappingExtensions
{
    public static InvoiceDto ToDto(this Invoice invoice)
    {
        return new InvoiceDto(
            invoice.Id,
            invoice.InvoiceNumber,
            invoice.IssueDate,
            invoice.DueDate,
            invoice.CustomerId,
            invoice.Customer?.Name ?? string.Empty,
            invoice.Subtotal,
            invoice.TaxAmount,
            invoice.TotalAmount,
            invoice.Status.ToString(),
            invoice.Notes,
            invoice.CreatedAt,
            invoice.UpdatedAt,
            invoice.CreatedBy,
            invoice.ApprovedBy,
            invoice.ApprovedAt,
            invoice.Items.Select(i => i.ToDto()).ToList()
        );
    }

    public static InvoiceItemDto ToDto(this InvoiceItem item)
    {
        return new InvoiceItemDto(
            item.Id,
            item.Description,
            item.Quantity,
            item.UnitPrice,
            item.TaxRate,
            item.Subtotal,
            item.TaxAmount,
            item.Total
        );
    }

    public static InvoiceListDto ToListDto(this Invoice invoice)
    {
        return new InvoiceListDto(
            invoice.Id,
            invoice.InvoiceNumber,
            invoice.IssueDate,
            invoice.DueDate,
            invoice.Customer?.Name ?? string.Empty,
            invoice.TotalAmount,
            invoice.Status.ToString(),
            invoice.CreatedAt
        );
    }
}
