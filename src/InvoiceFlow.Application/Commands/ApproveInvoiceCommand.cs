using InvoiceFlow.Application.DTOs;
using MediatR;

namespace InvoiceFlow.Application.Commands;

public record ApproveInvoiceCommand(
    Guid InvoiceId,
    string ApprovedBy,
    string? Comments
) : IRequest<InvoiceDto>;

public class ApproveInvoiceCommandHandler : IRequestHandler<ApproveInvoiceCommand, InvoiceDto>
{
    private readonly IInvoiceRepository _invoiceRepository;

    public ApproveInvoiceCommandHandler(IInvoiceRepository invoiceRepository)
    {
        _invoiceRepository = invoiceRepository;
    }

    public async Task<InvoiceDto> Handle(ApproveInvoiceCommand request, CancellationToken cancellationToken)
    {
        var invoice = await _invoiceRepository.GetByIdWithItemsAsync(request.InvoiceId, cancellationToken);
        if (invoice == null)
            throw new ArgumentException($"Invoice with ID {request.InvoiceId} not found");

        invoice.Approve(request.ApprovedBy, request.Comments);
        
        await _invoiceRepository.UpdateAsync(invoice, cancellationToken);
        
        return invoice.ToDto();
    }
}
