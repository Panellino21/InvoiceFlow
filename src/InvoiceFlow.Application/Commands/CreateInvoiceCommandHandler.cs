using InvoiceFlow.Application.DTOs;
using InvoiceFlow.Domain.Entities;
using InvoiceFlow.Domain.Interfaces;
using MediatR;

namespace InvoiceFlow.Application.Commands;

public class CreateInvoiceCommandHandler : IRequestHandler<CreateInvoiceCommand, InvoiceDto>
{
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly ICustomerRepository _customerRepository;

    public CreateInvoiceCommandHandler(
        IInvoiceRepository invoiceRepository,
        ICustomerRepository customerRepository)
    {
        _invoiceRepository = invoiceRepository;
        _customerRepository = customerRepository;
    }

    public async Task<InvoiceDto> Handle(CreateInvoiceCommand request, CancellationToken cancellationToken)
    {
        var customer = await _customerRepository.GetByIdAsync(request.CustomerId, cancellationToken);
        if (customer == null)
            throw new ArgumentException($"Customer with ID {request.CustomerId} not found");

        var invoiceNumber = await _invoiceRepository.GenerateInvoiceNumberAsync(cancellationToken);
        
        var invoice = Invoice.Create(
            invoiceNumber,
            request.CustomerId,
            request.IssueDate,
            request.DueDate,
            request.CreatedBy,
            request.Notes
        );

        foreach (var item in request.Items)
        {
            invoice.AddItem(
                item.Description,
                item.Quantity,
                item.UnitPrice,
                item.TaxRate
            );
        }

        await _invoiceRepository.AddAsync(invoice, cancellationToken);

        var savedInvoice = await _invoiceRepository.GetByIdWithItemsAsync(invoice.Id, cancellationToken);
        return savedInvoice!.ToDto();
    }
}
