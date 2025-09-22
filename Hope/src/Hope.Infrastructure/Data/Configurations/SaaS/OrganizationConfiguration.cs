using Hope.Core.Entities.SaaS;
using Hope.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hope.Infrastructure.Data.Configurations.SaaS;

public class OrganizationConfiguration : IEntityTypeConfiguration<Organization>
{
    public void Configure(EntityTypeBuilder<Organization> builder)
    {
        builder.ToTable("Organization", "SaaS");

        // Primary Key
        builder.HasKey(o => o.Id);

        // Required properties
        builder.Property(o => o.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(o => o.DisplayName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(o => o.ContactEmail)
            .IsRequired()
            .HasMaxLength(320);

        builder.Property(o => o.TimeZone)
            .IsRequired()
            .HasMaxLength(50)
            .HasDefaultValue("UTC");

        builder.Property(o => o.Currency)
            .IsRequired()
            .HasMaxLength(3)
            .HasDefaultValue("USD");

        builder.Property(o => o.Language)
            .IsRequired()
            .HasMaxLength(10)
            .HasDefaultValue("en-US");

        builder.Property(o => o.Status)
            .IsRequired()
            .HasDefaultValue(OrganizationStatus.Active);

        // Optional properties that can be NULL in database
        builder.Property(o => o.Description)
            .HasMaxLength(1000);

        builder.Property(o => o.Website)
            .HasMaxLength(500);

        builder.Property(o => o.ContactPhone)
            .HasMaxLength(50);

        builder.Property(o => o.BillingEmail)
            .HasMaxLength(320);

        builder.Property(o => o.LogoUrl)
            .HasMaxLength(500);

        // Address properties - these can be NULL in database but entity has default empty strings
        builder.Property(o => o.Address)
            .HasMaxLength(500)
            .HasDefaultValue("");

        builder.Property(o => o.City)
            .HasMaxLength(100)
            .HasDefaultValue("");

        builder.Property(o => o.State)
            .HasMaxLength(100)
            .HasDefaultValue("");

        builder.Property(o => o.Country)
            .HasMaxLength(100)
            .HasDefaultValue("");

        builder.Property(o => o.PostalCode)
            .HasMaxLength(20)
            .HasDefaultValue("");

        // Date properties
        builder.Property(o => o.TrialEndDate)
            .HasColumnType("datetime2");

        // JSON/Configuration properties
        builder.Property(o => o.Settings)
            .IsRequired()
            .HasColumnType("nvarchar(max)")
            .HasDefaultValue("{}");

        builder.Property(o => o.Features)
            .IsRequired()
            .HasColumnType("nvarchar(max)")
            .HasDefaultValue("{}");

        // Foreign key properties
        builder.Property(o => o.SubscriptionId)
            .IsRequired(false);

        // Computed properties - ignore these as they are calculated
        builder.Ignore(o => o.IsTrialActive);

        // Indexes
        builder.HasIndex(o => o.Name)
            .IsUnique()
            .HasDatabaseName("UQ_Organization_Name")
            .HasFilter("[IsDeleted] = 0");

        builder.HasIndex(o => o.ContactEmail)
            .HasDatabaseName("IX_Organization_ContactEmail");

        builder.HasIndex(o => o.Status)
            .HasDatabaseName("IX_Organization_Status");

        builder.HasIndex(o => o.TrialEndDate)
            .HasDatabaseName("IX_Organization_TrialEndDate")
            .HasFilter("[TrialEndDate] IS NOT NULL");

        // Relationships

        // One-to-many: Organization -> Users
        builder.HasMany(o => o.Users)
            .WithOne(u => u.Organization)
            .HasForeignKey(u => u.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);

        // One-to-many: Organization -> Hotels
        builder.HasMany(o => o.Hotels)
            .WithOne() // No navigation property back to Organization from Hotel
            .HasForeignKey("OrganizationId") // Use string to reference the property from TenantAwareEntity
            .OnDelete(DeleteBehavior.Restrict);

        // One-to-many: Organization -> Subscriptions
        builder.HasMany(o => o.Subscriptions)
            .WithOne(s => s.Organization)
            .HasForeignKey(s => s.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);

        // One-to-one: Organization -> Current Subscription (optional)
        builder.HasOne(o => o.CurrentSubscription)
            .WithMany() // No navigation property on Subscription back to Organization as CurrentSubscription
            .HasForeignKey(o => o.SubscriptionId)
            .OnDelete(DeleteBehavior.SetNull);

        // Soft delete query filter (inherited from AuditableEntity)
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}