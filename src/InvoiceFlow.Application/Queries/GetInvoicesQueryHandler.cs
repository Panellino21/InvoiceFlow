using InvoiceFlow.Application.DTOs;
using InvoiceFlow.Domain.Interfaces;
using MediatR;

namespace InvoiceFlow.Application.Queries;

public class GetInvoicesQueryHandler : IRequestHandler<GetInvoicesQuery, PagedResult<InvoiceListDto>>
{
    private readonly IInvoiceRepository _invoiceRepository;

    public GetInvoicesQueryHandler(IInvoiceRepository invoiceRepository)
    {
        _invoiceRepository = invoiceRepository;
    }

    public async Task<PagedResult<InvoiceListDto>> Handle(GetInvoicesQuery request, CancellationToken cancellationToken)
    {
        var (invoices, totalCount) = await _invoiceRepository.GetPagedAsync(
            request.Page,
            request.PageSize,
            request.Status,
            request.FromDate,
            request.ToDate,
            cancellationToken
        );

        var items = invoices.Select(i => i.ToListDto()).ToList();

        return new PagedResult<InvoiceListDto>(
            items,
            totalCount,
            request.Page,
            request.PageSize
        );
    }
}
