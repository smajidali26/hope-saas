using Hope.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hope.Infrastructure.Data.Configurations.Core;

/// <summary>
/// Entity configuration for Guest
/// </summary>
public class GuestConfiguration : IEntityTypeConfiguration<Guest>
{
    public void Configure(EntityTypeBuilder<Guest> builder)
    {
        builder.ToTable("Guest", "Core");

        builder.HasKey(x => x.Id);
        
        // Required properties
        builder.Property(x => x.FirstName)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(x => x.LastName)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(x => x.Email)
            .IsRequired()
            .HasMaxLength(320);
            
        builder.Property(x => x.PreferredLanguage)
            .IsRequired()
            .HasMaxLength(10)
            .HasDefaultValue("en-US");

        // Optional properties
        builder.Property(x => x.Phone)
            .HasMaxLength(50);
            
        builder.Property(x => x.Gender)
            .HasMaxLength(20)
            .HasConversion<string>();
            
        builder.Property(x => x.Nationality)
            .HasMaxLength(100);
            
        builder.Property(x => x.PassportNumber)
            .HasMaxLength(50);
            
        builder.Property(x => x.IdentificationNumber)
            .HasMaxLength(50);
            
        builder.Property(x => x.IdentificationType)
            .HasMaxLength(50);
            
        builder.Property(x => x.Address)
            .HasMaxLength(500);
            
        builder.Property(x => x.City)
            .HasMaxLength(100);
            
        builder.Property(x => x.State)
            .HasMaxLength(100);
            
        builder.Property(x => x.Country)
            .HasMaxLength(100);
            
        builder.Property(x => x.PostalCode)
            .HasMaxLength(20);
            
        builder.Property(x => x.EmergencyContactName)
            .HasMaxLength(200);
            
        builder.Property(x => x.EmergencyContactPhone)
            .HasMaxLength(50);
            
        builder.Property(x => x.LoyaltyLevel)
            .IsRequired()
            .HasMaxLength(20)
            .HasConversion<string>()
            .HasDefaultValue(LoyaltyLevel.Standard);
            
        builder.Property(x => x.Notes)
            .HasMaxLength(2000);
            
        builder.Property(x => x.BlacklistReason)
            .HasMaxLength(500);

        // Boolean properties with defaults
        builder.Property(x => x.IsVIP)
            .IsRequired()
            .HasDefaultValue(false);
            
        builder.Property(x => x.IsBlacklisted)
            .IsRequired()
            .HasDefaultValue(false);
            
        builder.Property(x => x.MarketingConsent)
            .IsRequired()
            .HasDefaultValue(true);

        // Numeric properties with defaults
        builder.Property(x => x.LoyaltyPoints)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(x => x.TotalStays)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(x => x.TotalSpent)
            .IsRequired()
            .HasColumnType("decimal(18,2)")
            .HasDefaultValue(0);

        // Date properties
        builder.Property(x => x.DateOfBirth)
            .HasColumnType("date");
            
        builder.Property(x => x.LastStayDate)
            .HasColumnType("date");

        // JSON/Large text properties
        builder.Property(x => x.CommunicationPreferences)
            .HasColumnType("nvarchar(max)");

        // Unique constraint
        builder.HasIndex(x => new { x.OrganizationId, x.Email })
            .IsUnique()
            .HasDatabaseName("UQ_Guest_OrganizationId_Email")
            .HasFilter("[IsDeleted] = 0");

        // Regular indexes to match database schema
        builder.HasIndex(x => x.OrganizationId)
            .HasDatabaseName("IX_Guest_OrganizationId");
            
        builder.HasIndex(x => new { x.LastName, x.FirstName })
            .HasDatabaseName("IX_Guest_LastName_FirstName");
            
        builder.HasIndex(x => x.Phone)
            .HasDatabaseName("IX_Guest_Phone");
            
        builder.HasIndex(x => x.LoyaltyLevel)
            .HasDatabaseName("IX_Guest_LoyaltyLevel");
            
        builder.HasIndex(x => x.LoyaltyPoints)
            .HasDatabaseName("IX_Guest_LoyaltyPoints");
            
        builder.HasIndex(x => x.TotalStays)
            .HasDatabaseName("IX_Guest_TotalStays");
            
        builder.HasIndex(x => x.IsVIP)
            .HasDatabaseName("IX_Guest_IsVIP");
            
        builder.HasIndex(x => x.IsBlacklisted)
            .HasDatabaseName("IX_Guest_IsBlacklisted");
            
        builder.HasIndex(x => x.LastStayDate)
            .HasDatabaseName("IX_Guest_LastStayDate");
            
        builder.HasIndex(x => x.PassportNumber)
            .HasDatabaseName("IX_Guest_PassportNumber")
            .HasFilter("[PassportNumber] IS NOT NULL");
            
        builder.HasIndex(x => x.IdentificationNumber)
            .HasDatabaseName("IX_Guest_IdentificationNumber")
            .HasFilter("[IdentificationNumber] IS NOT NULL");
            
        builder.HasIndex(x => new { x.OrganizationId, x.LoyaltyLevel })
            .HasDatabaseName("IX_Guest_OrganizationId_LoyaltyLevel")
            .HasFilter("[IsDeleted] = 0");

        // Relationships
        builder.HasMany(x => x.Reservations)
            .WithOne(x => x.Guest)
            .HasForeignKey(x => x.GuestId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasMany(x => x.Preferences)
            .WithOne(x => x.Guest)
            .HasForeignKey(x => x.GuestId)
            .OnDelete(DeleteBehavior.Cascade);

        // Soft delete query filter
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}