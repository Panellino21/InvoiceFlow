using FluentAssertions;
using InvoiceFlow.Domain.Entities;
using Xunit;

namespace InvoiceFlow.UnitTests.Domain;

public class InvoiceTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateInvoice()
    {
        // Arrange
        var invoiceNumber = "INV-2024-000001";
        var customerId = Guid.NewGuid();
        var issueDate = DateTime.UtcNow;
        var dueDate = issueDate.AddDays(30);
        var createdBy = "user@example.com";

        // Act
        var invoice = Invoice.Create(invoiceNumber, customerId, issueDate, dueDate, createdBy);

        // Assert
        invoice.Should().NotBeNull();
        invoice.InvoiceNumber.Should().Be(invoiceNumber);
        invoice.CustomerId.Should().Be(customerId);
        invoice.Status.Should().Be(InvoiceStatus.Draft);
        invoice.TotalAmount.Should().Be(0);
    }

    [Fact]
    public void Create_WithDueDateBeforeIssueDate_ShouldThrowException()
    {
        // Arrange
        var issueDate = DateTime.UtcNow;
        var dueDate = issueDate.AddDays(-1);

        // Act
        var action = () => Invoice.Create("INV-001", Guid.NewGuid(), issueDate, dueDate, "user");

        // Assert
        action.Should().Throw<ArgumentException>()
            .WithMessage("*Due date cannot be before issue date*");
    }

    [Fact]
    public void AddItem_ToNewInvoice_ShouldCalculateTotals()
    {
        // Arrange
        var invoice = Invoice.Create("INV-001", Guid.NewGuid(), DateTime.UtcNow, DateTime.UtcNow.AddDays(30), "user");

        // Act
        invoice.AddItem("Service A", 2, 100m, 0.22m);

        // Assert
        invoice.Subtotal.Should().Be(200m);
        invoice.TaxAmount.Should().Be(44m);
        invoice.TotalAmount.Should().Be(244m);
        invoice.Items.Should().HaveCount(1);
    }

    [Fact]
    public void Submit_DraftInvoiceWithItems_ShouldChangeToPendingApproval()
    {
        // Arrange
        var invoice = Invoice.Create("INV-001", Guid.NewGuid(), DateTime.UtcNow, DateTime.UtcNow.AddDays(30), "user");
        invoice.AddItem("Service", 1, 100m);

        // Act
        invoice.Submit();

        // Assert
        invoice.Status.Should().Be(InvoiceStatus.PendingApproval);
    }

    [Fact]
    public void Submit_InvoiceWithoutItems_ShouldThrowException()
    {
        // Arrange
        var invoice = Invoice.Create("INV-001", Guid.NewGuid(), DateTime.UtcNow, DateTime.UtcNow.AddDays(30), "user");

        // Act
        var action = () => invoice.Submit();

        // Assert
        action.Should().Throw<InvalidOperationException>()
            .WithMessage("*at least one item*");
    }

    [Fact]
    public void Approve_PendingInvoice_ShouldChangeToApproved()
    {
        // Arrange
        var invoice = Invoice.Create("INV-001", Guid.NewGuid(), DateTime.UtcNow, DateTime.UtcNow.AddDays(30), "user");
        invoice.AddItem("Service", 1, 100m);
        invoice.Submit();

        // Act
        invoice.Approve("approver@example.com", "Looks good!");

        // Assert
        invoice.Status.Should().Be(InvoiceStatus.Approved);
        invoice.ApprovedBy.Should().Be("approver@example.com");
        invoice.ApprovedAt.Should().NotBeNull();
        invoice.Approvals.Should().HaveCount(1);
    }

    [Fact]
    public void Reject_PendingInvoice_ShouldChangeToRejected()
    {
        // Arrange
        var invoice = Invoice.Create("INV-001", Guid.NewGuid(), DateTime.UtcNow, DateTime.UtcNow.AddDays(30), "user");
        invoice.AddItem("Service", 1, 100m);
        invoice.Submit();

        // Act
        invoice.Reject("reviewer@example.com", "Missing information");

        // Assert
        invoice.Status.Should().Be(InvoiceStatus.Rejected);
        invoice.Approvals.Should().HaveCount(1);
    }

    [Fact]
    public void Reject_WithoutReason_ShouldThrowException()
    {
        // Arrange
        var invoice = Invoice.Create("INV-001", Guid.NewGuid(), DateTime.UtcNow, DateTime.UtcNow.AddDays(30), "user");
        invoice.AddItem("Service", 1, 100m);
        invoice.Submit();

        // Act
        var action = () => invoice.Reject("reviewer", "");

        // Assert
        action.Should().Throw<ArgumentException>()
            .WithMessage("*Rejection reason is required*");
    }
}
