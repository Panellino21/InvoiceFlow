using InvoiceFlow.Application.DTOs;
using InvoiceFlow.Domain.Entities;
using MediatR;

namespace InvoiceFlow.Application.Queries;

public record GetInvoicesQuery(
    int Page = 1,
    int PageSize = 10,
    InvoiceStatus? Status = null,
    DateTime? FromDate = null,
    DateTime? ToDate = null
) : IRequest<PagedResult<InvoiceListDto>>;

public record PagedResult<T>(
    IEnumerable<T> Items,
    int TotalCount,
    int Page,
    int PageSize
)
{
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasNextPage => Page < TotalPages;
    public bool HasPreviousPage => Page > 1;
}
