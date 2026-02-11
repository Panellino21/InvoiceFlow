using InvoiceFlow.Application.DTOs;
using MediatR;

namespace InvoiceFlow.Application.Commands;

public record CreateInvoiceCommand(
    Guid CustomerId,
    DateTime IssueDate,
    DateTime DueDate,
    string? Notes,
    List<CreateInvoiceItemDto> Items,
    string CreatedBy
) : IRequest<InvoiceDto>;
