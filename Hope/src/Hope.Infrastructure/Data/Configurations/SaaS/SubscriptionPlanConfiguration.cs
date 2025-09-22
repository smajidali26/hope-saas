using Hope.Core.Entities.SaaS;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hope.Infrastructure.Data.Configurations.SaaS;

/// <summary>
/// Entity configuration for SubscriptionPlan
/// </summary>
public class SubscriptionPlanConfiguration : IEntityTypeConfiguration<SubscriptionPlan>
{
    public void Configure(EntityTypeBuilder<SubscriptionPlan> builder)
    {
        builder.ToTable("SubscriptionPlan", "SaaS");

        builder.HasKey(x => x.Id);
        
        // Required properties
        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(x => x.DisplayName)
            .IsRequired()
            .HasMaxLength(200);
            
        builder.Property(x => x.BillingPeriod)
            .IsRequired()
            .HasConversion<int>()
            .HasDefaultValue(BillingPeriod.Monthly);
            
        builder.Property(x => x.Price)
            .IsRequired()
            .HasColumnType("decimal(18,2)");
            
        builder.Property(x => x.Currency)
            .IsRequired()
            .HasMaxLength(3)
            .HasDefaultValue("USD");
            
        builder.Property(x => x.IsActive)
            .IsRequired()
            .HasDefaultValue(true);
            
        builder.Property(x => x.IsPublic)
            .IsRequired()
            .HasDefaultValue(true);
            
        builder.Property(x => x.SortOrder)
            .IsRequired()
            .HasDefaultValue(0);

        // Optional properties
        builder.Property(x => x.Description)
            .HasMaxLength(1000);
            
        // Properties that exist in database but are mapped differently
        builder.Property<int?>("TrialPeriodDays"); // Database column not in domain
        builder.Property<int?>("MaxEvents"); // Database column not in domain
        builder.Property<decimal>("SetupFee") // Database column not in domain
            .HasColumnType("decimal(18,2)")
            .HasDefaultValue(0);
        builder.Property<string?>("CancellationPolicy") // Database column not in domain
            .HasMaxLength(1000);

        // Feature limit properties
        builder.Property(x => x.MaxHotels);
        builder.Property(x => x.MaxUsers);
        builder.Property(x => x.MaxRooms);

        // JSON configuration properties
        builder.Property(x => x.Features)
            .IsRequired()
            .HasColumnType("nvarchar(max)")
            .HasDefaultValue("{}");

        // Properties that exist in domain but NOT in database - these need to be ignored
        builder.Ignore(x => x.HasAdvancedAnalytics);
        builder.Ignore(x => x.HasAIFeatures);
        builder.Ignore(x => x.HasEventManagement);
        builder.Ignore(x => x.HasInventoryManagement);
        builder.Ignore(x => x.HasMultiLanguageSupport);
        builder.Ignore(x => x.HasApiAccess);
        builder.Ignore(x => x.HasCustomBranding);
        builder.Ignore(x => x.HasPrioritySupport);
        builder.Ignore(x => x.Limitations);

        // Unique constraints
        builder.HasIndex(x => x.Name)
            .IsUnique()
            .HasDatabaseName("UQ_SubscriptionPlan_Name")
            .HasFilter("[IsDeleted] = 0");

        // Regular indexes
        builder.HasIndex(x => x.IsActive)
            .HasDatabaseName("IX_SubscriptionPlan_IsActive");
            
        builder.HasIndex(x => x.IsPublic)
            .HasDatabaseName("IX_SubscriptionPlan_IsPublic");
            
        builder.HasIndex(x => x.Price)
            .HasDatabaseName("IX_SubscriptionPlan_Price");
            
        builder.HasIndex(x => x.SortOrder)
            .HasDatabaseName("IX_SubscriptionPlan_SortOrder");
            
        builder.HasIndex(x => new { x.IsPublic, x.SortOrder })
            .HasDatabaseName("IX_SubscriptionPlan_IsPublic_SortOrder")
            .HasFilter("[IsDeleted] = 0 AND [IsActive] = 1");

        // Relationships
        builder.HasMany(x => x.Subscriptions)
            .WithOne(x => x.SubscriptionPlan)
            .HasForeignKey(x => x.SubscriptionPlanId)
            .OnDelete(DeleteBehavior.Restrict);

        // Soft delete query filter
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}