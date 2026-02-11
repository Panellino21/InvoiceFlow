using InvoiceFlow.Application.Commands;
using InvoiceFlow.Application.DTOs;
using InvoiceFlow.Application.Queries;
using InvoiceFlow.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace InvoiceFlow.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InvoicesController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<InvoicesController> _logger;

    public InvoicesController(IMediator mediator, ILogger<InvoicesController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Get paginated list of invoices
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PagedResult<InvoiceListDto>>> GetInvoices(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] InvoiceStatus? status = null,
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null,
        CancellationToken cancellationToken = default)
    {
        var query = new GetInvoicesQuery(page, pageSize, status, fromDate, toDate);
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Get invoice by ID
    /// </summary>
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<InvoiceDto>> GetInvoice(Guid id, CancellationToken cancellationToken)
    {
        var query = new GetInvoiceByIdQuery(id);
        var result = await _mediator.Send(query, cancellationToken);
        
        if (result == null)
            return NotFound();
            
        return Ok(result);
    }

    /// <summary>
    /// Create a new invoice
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<InvoiceDto>> CreateInvoice(
        [FromBody] CreateInvoiceDto dto,
        CancellationToken cancellationToken)
    {
        var command = new CreateInvoiceCommand(
            dto.CustomerId,
            dto.IssueDate,
            dto.DueDate,
            dto.Notes,
            dto.Items,
            "system" // TODO: Get from authenticated user
        );

        var result = await _mediator.Send(command, cancellationToken);
        
        _logger.LogInformation("Invoice {InvoiceNumber} created successfully", result.InvoiceNumber);
        
        return CreatedAtAction(nameof(GetInvoice), new { id = result.Id }, result);
    }

    /// <summary>
    /// Approve an invoice
    /// </summary>
    [HttpPost("{id:guid}/approve")]
    public async Task<ActionResult<InvoiceDto>> ApproveInvoice(
        Guid id,
        [FromBody] ApproveRejectRequest request,
        CancellationToken cancellationToken)
    {
        var command = new ApproveInvoiceCommand(id, "system", request.Comments);
        var result = await _mediator.Send(command, cancellationToken);
        
        _logger.LogInformation("Invoice {Id} approved", id);
        
        return Ok(result);
    }

    /// <summary>
    /// Reject an invoice
    /// </summary>
    [HttpPost("{id:guid}/reject")]
    public async Task<ActionResult<InvoiceDto>> RejectInvoice(
        Guid id,
        [FromBody] ApproveRejectRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Reason))
            return BadRequest("Rejection reason is required");

        var command = new RejectInvoiceCommand(id, "system", request.Reason!);
        var result = await _mediator.Send(command, cancellationToken);
        
        _logger.LogInformation("Invoice {Id} rejected", id);
        
        return Ok(result);
    }
}

public record ApproveRejectRequest(string? Comments, string? Reason);
