using Hope.Core.Entities.SaaS;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hope.Infrastructure.Data.Configurations.SaaS;

/// <summary>
/// Entity configuration for Invoice
/// </summary>
public class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
{
    public void Configure(EntityTypeBuilder<Invoice> builder)
    {
        builder.ToTable("Invoice", "SaaS");

        builder.HasKey(x => x.Id);

        // Required properties
        builder.Property(x => x.OrganizationId)
            .IsRequired();
            
        builder.Property(x => x.SubscriptionId)
            .IsRequired();
            
        builder.Property(x => x.InvoiceNumber)
            .IsRequired()
            .HasMaxLength(50);
            
        builder.Property(x => x.Status)
            .IsRequired()
            .HasConversion<int>(); // Database stores as INT
            
        builder.Property(x => x.IssueDate)
            .IsRequired()
            .HasColumnType("date");
            
        builder.Property(x => x.DueDate)
            .IsRequired()
            .HasColumnType("date");
            
        // Map property name differences
        builder.Property(x => x.SubTotal)
            .HasColumnName("SubtotalAmount")
            .IsRequired()
            .HasColumnType("decimal(18,2)");
            
        builder.Property(x => x.TaxAmount)
            .IsRequired()
            .HasColumnType("decimal(18,2)");
            
        builder.Property(x => x.DiscountAmount)
            .IsRequired()
            .HasColumnType("decimal(18,2)")
            .HasDefaultValue(0);
            
        builder.Property(x => x.CreditAmount)
            .IsRequired()
            .HasColumnType("decimal(18,2)")
            .HasDefaultValue(0);
            
        builder.Property(x => x.TotalAmount)
            .IsRequired()
            .HasColumnType("decimal(18,2)");
            
        builder.Property(x => x.TaxRate)
            .IsRequired()
            .HasColumnType("decimal(5,2)")
            .HasDefaultValue(0);
            
        builder.Property(x => x.Currency)
            .IsRequired()
            .HasMaxLength(3)
            .HasDefaultValue("USD");
            
        builder.Property(x => x.PaymentMethod)
            .HasMaxLength(50);
            
        builder.Property(x => x.PaymentReference)
            .HasMaxLength(255);
            
        builder.Property(x => x.BillingPeriodStart)
            .IsRequired()
            .HasColumnType("date");
            
        builder.Property(x => x.BillingPeriodEnd)
            .IsRequired()
            .HasColumnType("date");
            
        builder.Property(x => x.Notes)
            .IsRequired()
            .HasMaxLength(1000)
            .HasDefaultValue("");

        // Optional properties
        builder.Property(x => x.PaidDate)
            .HasColumnType("date");

        // Properties that exist in domain but need to be added to database
        // These will be ignored until migration adds them
        builder.Ignore(x => x.ExternalInvoiceId);
        builder.Ignore(x => x.PaymentMethodId);
        builder.Ignore(x => x.PaymentTransactionId);
        builder.Ignore(x => x.FailureReason);

        // Unique constraints
        builder.HasIndex(x => x.InvoiceNumber)
            .IsUnique()
            .HasDatabaseName("UQ_Invoice_InvoiceNumber");

        // Regular indexes
        builder.HasIndex(x => x.OrganizationId)
            .HasDatabaseName("IX_Invoice_OrganizationId");
            
        builder.HasIndex(x => x.SubscriptionId)
            .HasDatabaseName("IX_Invoice_SubscriptionId");
            
        builder.HasIndex(x => x.Status)
            .HasDatabaseName("IX_Invoice_Status");
            
        builder.HasIndex(x => x.IssueDate)
            .HasDatabaseName("IX_Invoice_IssueDate");
            
        builder.HasIndex(x => x.DueDate)
            .HasDatabaseName("IX_Invoice_DueDate");
            
        builder.HasIndex(x => x.PaidDate)
            .HasDatabaseName("IX_Invoice_PaidDate");
            
        builder.HasIndex(x => new { x.OrganizationId, x.Status })
            .HasDatabaseName("IX_Invoice_OrganizationId_Status")
            .HasFilter("[IsDeleted] = 0");
            
        builder.HasIndex(x => new { x.Status, x.DueDate })
            .HasDatabaseName("IX_Invoice_Status_DueDate")
            .HasFilter("[IsDeleted] = 0");

        // Relationships
        builder.HasOne(x => x.Organization)
            .WithMany() // No navigation property from Organization to Invoices
            .HasForeignKey(x => x.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(x => x.Subscription)
            .WithMany(x => x.Invoices)
            .HasForeignKey(x => x.SubscriptionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.LineItems)
            .WithOne(x => x.Invoice)
            .HasForeignKey(x => x.InvoiceId)
            .OnDelete(DeleteBehavior.Cascade);

        // Soft delete query filter
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}

/// <summary>
/// Entity configuration for InvoiceLineItem
/// </summary>
public class InvoiceLineItemConfiguration : IEntityTypeConfiguration<InvoiceLineItem>
{
    public void Configure(EntityTypeBuilder<InvoiceLineItem> builder)
    {
        builder.ToTable("InvoiceLineItem", "SaaS");

        builder.HasKey(x => x.Id);
        
        // Required properties
        builder.Property(x => x.InvoiceId)
            .IsRequired();
            
        builder.Property(x => x.Description)
            .IsRequired()
            .HasMaxLength(500);
            
        builder.Property(x => x.Quantity)
            .IsRequired();
            
        builder.Property(x => x.UnitPrice)
            .IsRequired()
            .HasColumnType("decimal(18,2)");
            
        builder.Property(x => x.TotalPrice)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        // Optional properties
        builder.Property(x => x.PeriodStart)
            .HasColumnType("date");
            
        builder.Property(x => x.PeriodEnd)
            .HasColumnType("date");

        // Indexes
        builder.HasIndex(x => x.InvoiceId)
            .HasDatabaseName("IX_InvoiceLineItem_InvoiceId");
            
        builder.HasIndex(x => x.PeriodStart)
            .HasDatabaseName("IX_InvoiceLineItem_PeriodStart");
            
        builder.HasIndex(x => x.PeriodEnd)
            .HasDatabaseName("IX_InvoiceLineItem_PeriodEnd");

        // Relationships
        builder.HasOne(x => x.Invoice)
            .WithMany(x => x.LineItems)
            .HasForeignKey(x => x.InvoiceId)
            .OnDelete(DeleteBehavior.Cascade);

        // Soft delete query filter
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}