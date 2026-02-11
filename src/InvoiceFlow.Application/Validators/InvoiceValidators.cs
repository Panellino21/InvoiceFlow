using FluentValidation;
using InvoiceFlow.Application.Commands;

namespace InvoiceFlow.Application.Validators;

public class CreateInvoiceCommandValidator : AbstractValidator<CreateInvoiceCommand>
{
    public CreateInvoiceCommandValidator()
    {
        RuleFor(x => x.CustomerId)
            .NotEmpty()
            .WithMessage("Customer is required");

        RuleFor(x => x.IssueDate)
            .NotEmpty()
            .WithMessage("Issue date is required");

        RuleFor(x => x.DueDate)
            .NotEmpty()
            .WithMessage("Due date is required")
            .GreaterThanOrEqualTo(x => x.IssueDate)
            .WithMessage("Due date must be on or after issue date");

        RuleFor(x => x.Items)
            .NotEmpty()
            .WithMessage("At least one item is required");

        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.Description)
                .NotEmpty()
                .WithMessage("Item description is required")
                .MaximumLength(500)
                .WithMessage("Item description cannot exceed 500 characters");

            item.RuleFor(i => i.Quantity)
                .GreaterThan(0)
                .WithMessage("Quantity must be greater than zero");

            item.RuleFor(i => i.UnitPrice)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Unit price cannot be negative");

            item.RuleFor(i => i.TaxRate)
                .InclusiveBetween(0, 1)
                .WithMessage("Tax rate must be between 0 and 1 (e.g., 0.22 for 22%)");
        });

        RuleFor(x => x.CreatedBy)
            .NotEmpty()
            .WithMessage("Creator is required");
    }
}

public class ApproveInvoiceCommandValidator : AbstractValidator<ApproveInvoiceCommand>
{
    public ApproveInvoiceCommandValidator()
    {
        RuleFor(x => x.InvoiceId)
            .NotEmpty()
            .WithMessage("Invoice ID is required");

        RuleFor(x => x.ApprovedBy)
            .NotEmpty()
            .WithMessage("Approver is required");
    }
}

public class RejectInvoiceCommandValidator : AbstractValidator<RejectInvoiceCommand>
{
    public RejectInvoiceCommandValidator()
    {
        RuleFor(x => x.InvoiceId)
            .NotEmpty()
            .WithMessage("Invoice ID is required");

        RuleFor(x => x.RejectedBy)
            .NotEmpty()
            .WithMessage("Rejector is required");

        RuleFor(x => x.Reason)
            .NotEmpty()
            .WithMessage("Rejection reason is required")
            .MaximumLength(1000)
            .WithMessage("Rejection reason cannot exceed 1000 characters");
    }
}
