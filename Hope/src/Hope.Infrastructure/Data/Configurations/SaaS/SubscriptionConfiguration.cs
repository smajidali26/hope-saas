using Hope.Core.Entities;
using Hope.Core.Entities.SaaS;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hope.Infrastructure.Data.Configurations.SaaS;

/// <summary>
/// Entity configuration for Subscription
/// </summary>
public class SubscriptionConfiguration : IEntityTypeConfiguration<Subscription>
{
    public void Configure(EntityTypeBuilder<Subscription> builder)
    {
        builder.ToTable("Subscription", "SaaS");

        builder.HasKey(x => x.Id);
        
        // Required properties
        builder.Property(x => x.OrganizationId)
            .IsRequired();
            
        builder.Property(x => x.SubscriptionPlanId)
            .IsRequired();
            
        builder.Property(x => x.Status)
            .IsRequired()
            .HasConversion<int>(); // Database stores as INT
            
        builder.Property(x => x.StartDate)
            .IsRequired()
            .HasColumnType("date");
            
        builder.Property(x => x.AutoRenew)
            .IsRequired()
            .HasDefaultValue(true);

        // Properties that exist in both domain and database
        builder.Property(x => x.TrialStartDate)
            .HasColumnType("date");
            
        builder.Property(x => x.IsInTrial)
            .IsRequired()
            .HasDefaultValue(false);
            
        builder.Property(x => x.PaymentStatus)
            .IsRequired()
            .HasConversion<int>()
            .HasDefaultValue(PaymentStatus.Pending);
            
        builder.Property(x => x.LastPaymentDate)
            .HasColumnType("date");
            
        builder.Property(x => x.BillingEmail)
            .HasMaxLength(320);
            
        builder.Property(x => x.PaymentMethod)
            .HasMaxLength(50);
            
        builder.Property(x => x.DiscountPercentage)
            .IsRequired()
            .HasColumnType("decimal(5,2)")
            .HasDefaultValue(0);
            
        builder.Property(x => x.DiscountAmount)
            .IsRequired()
            .HasColumnType("decimal(18,2)")
            .HasDefaultValue(0);
            
        builder.Property(x => x.CancelledBy);

        // Optional date properties
        builder.Property(x => x.EndDate)
            .HasColumnType("date");
            
        builder.Property(x => x.TrialEndDate)
            .HasColumnType("date");
            
        builder.Property<DateTime?>("NextBillingDate")
            .HasColumnType("date");
            
        builder.Property<DateTime?>("CancelledAt")
            .HasColumnName("CancellationDate")
            .HasColumnType("date");
            
        builder.Property(x => x.CancellationReason)
            .HasMaxLength(500);
            
        builder.Property(x => x.Notes)
            .HasMaxLength(1000);

        // Properties that exist in domain but are NOT in database - these need to be ignored
        builder.Ignore(x => x.ExternalSubscriptionId);
        builder.Ignore(x => x.ExternalCustomerId);
        builder.Ignore(x => x.Amount);
        builder.Ignore(x => x.Currency);
        builder.Ignore(x => x.BillingPeriod);
        builder.Ignore(x => x.PaymentMethodId);
        builder.Ignore(x => x.CurrentHotelCount);
        builder.Ignore(x => x.CurrentUserCount);
        builder.Ignore(x => x.CurrentRoomCount);

        // Indexes
        builder.HasIndex(x => x.OrganizationId)
            .HasDatabaseName("IX_Subscription_OrganizationId");
            
        builder.HasIndex(x => x.SubscriptionPlanId)
            .HasDatabaseName("IX_Subscription_SubscriptionPlanId");
            
        builder.HasIndex(x => x.Status)
            .HasDatabaseName("IX_Subscription_Status");
            
        builder.HasIndex(x => x.PaymentStatus)
            .HasDatabaseName("IX_Subscription_PaymentStatus");
            
        builder.HasIndex(x => x.NextBillingDate)
            .HasDatabaseName("IX_Subscription_NextBillingDate");
            
        builder.HasIndex(x => x.TrialEndDate)
            .HasDatabaseName("IX_Subscription_TrialEndDate");
            
        builder.HasIndex(x => new { x.OrganizationId, x.Status })
            .HasDatabaseName("IX_Subscription_OrganizationId_Status")
            .HasFilter("[IsDeleted] = 0");

        // Relationships
        builder.HasOne(x => x.Organization)
            .WithMany(x => x.Subscriptions)
            .HasForeignKey(x => x.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(x => x.SubscriptionPlan)
            .WithMany(x => x.Subscriptions)
            .HasForeignKey(x => x.SubscriptionPlanId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasMany(x => x.Invoices)
            .WithOne(x => x.Subscription)
            .HasForeignKey(x => x.SubscriptionId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasMany(x => x.UsageRecords)
            .WithOne(x => x.Subscription)
            .HasForeignKey(x => x.SubscriptionId)
            .OnDelete(DeleteBehavior.Cascade);

        // Soft delete query filter
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}