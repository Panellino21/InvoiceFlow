using InvoiceFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InvoiceFlow.Infrastructure.Persistence;

public class InvoiceFlowDbContext : DbContext
{
    public InvoiceFlowDbContext(DbContextOptions<InvoiceFlowDbContext> options)
        : base(options)
    {
    }

    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<InvoiceItem> InvoiceItems => Set<InvoiceItem>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<InvoiceApproval> InvoiceApprovals => Set<InvoiceApproval>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Invoice>(entity =>
        {
            entity.ToTable("Invoices");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.InvoiceNumber)
                .IsRequired()
                .HasMaxLength(50);
            
            entity.Property(e => e.Subtotal)
                .HasPrecision(18, 2);
            
            entity.Property(e => e.TaxAmount)
                .HasPrecision(18, 2);
            
            entity.Property(e => e.TotalAmount)
                .HasPrecision(18, 2);
            
            entity.Property(e => e.Notes)
                .HasMaxLength(2000);
            
            entity.Property(e => e.CreatedBy)
                .IsRequired()
                .HasMaxLength(100);
            
            entity.Property(e => e.ApprovedBy)
                .HasMaxLength(100);

            entity.HasOne(e => e.Customer)
                .WithMany(c => c.Invoices)
                .HasForeignKey(e => e.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(e => e.Items)
                .WithOne()
                .HasForeignKey(i => i.InvoiceId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(e => e.Approvals)
                .WithOne()
                .HasForeignKey(a => a.InvoiceId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => e.InvoiceNumber).IsUnique();
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.IssueDate);
            entity.HasIndex(e => e.CustomerId);
        });

        modelBuilder.Entity<InvoiceItem>(entity =>
        {
            entity.ToTable("InvoiceItems");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Description)
                .IsRequired()
                .HasMaxLength(500);
            
            entity.Property(e => e.UnitPrice)
                .HasPrecision(18, 2);
            
            entity.Property(e => e.TaxRate)
                .HasPrecision(5, 4);
            
            entity.Property(e => e.Subtotal)
                .HasPrecision(18, 2);
            
            entity.Property(e => e.TaxAmount)
                .HasPrecision(18, 2);
            
            entity.Property(e => e.Total)
                .HasPrecision(18, 2);
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.ToTable("Customers");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(200);
            
            entity.Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(200);
            
            entity.Property(e => e.Phone)
                .HasMaxLength(50);
            
            entity.Property(e => e.VatNumber)
                .IsRequired()
                .HasMaxLength(20);
            
            entity.Property(e => e.FiscalCode)
                .HasMaxLength(20);

            entity.OwnsOne(e => e.BillingAddress, address =>
            {
                address.Property(a => a.Street).HasColumnName("BillingStreet").HasMaxLength(200);
                address.Property(a => a.City).HasColumnName("BillingCity").HasMaxLength(100);
                address.Property(a => a.Province).HasColumnName("BillingProvince").HasMaxLength(50);
                address.Property(a => a.PostalCode).HasColumnName("BillingPostalCode").HasMaxLength(20);
                address.Property(a => a.Country).HasColumnName("BillingCountry").HasMaxLength(10);
            });

            entity.OwnsOne(e => e.ShippingAddress, address =>
            {
                address.Property(a => a.Street).HasColumnName("ShippingStreet").HasMaxLength(200);
                address.Property(a => a.City).HasColumnName("ShippingCity").HasMaxLength(100);
                address.Property(a => a.Province).HasColumnName("ShippingProvince").HasMaxLength(50);
                address.Property(a => a.PostalCode).HasColumnName("ShippingPostalCode").HasMaxLength(20);
                address.Property(a => a.Country).HasColumnName("ShippingCountry").HasMaxLength(10);
            });

            entity.HasIndex(e => e.VatNumber).IsUnique();
            entity.HasIndex(e => e.Email);
        });

        modelBuilder.Entity<InvoiceApproval>(entity =>
        {
            entity.ToTable("InvoiceApprovals");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.ApproverUserId)
                .IsRequired()
                .HasMaxLength(100);
            
            entity.Property(e => e.Comments)
                .HasMaxLength(1000);

            entity.HasIndex(e => e.InvoiceId);
        });
    }
}
