using Hope.Core.Entities.SaaS;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hope.Infrastructure.Data.Configurations.SaaS;

/// <summary>
/// Entity configuration for User
/// </summary>
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("User", "SaaS");

        builder.HasKey(x => x.Id);
        
        // Required properties
        builder.Property(x => x.Email)
            .IsRequired()
            .HasMaxLength(320);
            
        builder.Property(x => x.PasswordHash)
            .IsRequired()
            .HasMaxLength(255);
            
        builder.Property(x => x.FirstName)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(x => x.LastName)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(x => x.Status)
            .IsRequired()
            .HasDefaultValue(UserStatus.Active);
            
        builder.Property(x => x.TimeZone)
            .IsRequired()
            .HasMaxLength(50)
            .HasDefaultValue("UTC");
            
        builder.Property(x => x.Language)
            .IsRequired()
            .HasMaxLength(10)
            .HasDefaultValue("en-US");
            
        builder.Property(x => x.PasswordChangedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");

        // Boolean properties with defaults
        builder.Property(x => x.EmailConfirmed)
            .IsRequired()
            .HasDefaultValue(false);
            
        builder.Property(x => x.TwoFactorEnabled)
            .IsRequired()
            .HasDefaultValue(false);
            
        builder.Property(x => x.LoginAttempts)
            .IsRequired()
            .HasDefaultValue(0);

        // Optional properties
        builder.Property(x => x.PhoneNumber)
            .HasMaxLength(50);
            
        builder.Property(x => x.EmailConfirmationToken)
            .HasMaxLength(255);
            
        builder.Property(x => x.PasswordResetToken)
            .HasMaxLength(255);

        builder.Property(x => x.PasswordResetTokenExpires)
            .HasColumnType("datetime2");
            
        builder.Property(x => x.TwoFactorSecret)
            .HasMaxLength(255);
            
        builder.Property(x => x.Avatar)
            .HasMaxLength(500);
            
        builder.Property(x => x.Preferences)
            .HasColumnType("nvarchar(max)");

        // Date properties
        builder.Property(x => x.LastLoginAt)
            .HasColumnType("datetime2");

        builder.Property(x => x.LockedOutUntil)
            .HasColumnType("datetime2");

        // Ignore computed/compatibility properties that don't exist in database
        builder.Ignore(x => x.ProfilePictureUrl); // This is mapped to Avatar property
        builder.Ignore(x => x.PasswordResetTokenExpiry); // This is mapped to PasswordResetTokenExpires property

        // Unique constraint
        builder.HasIndex(x => x.Email)
            .IsUnique()
            .HasDatabaseName("UQ_User_Email")
            .HasFilter("[IsDeleted] = 0");

        // Regular indexes matching database schema
        builder.HasIndex(x => x.OrganizationId)
            .HasDatabaseName("IX_User_OrganizationId");
            
        builder.HasIndex(x => x.Status)
            .HasDatabaseName("IX_User_Status");
            
        builder.HasIndex(x => x.LastLoginAt)
            .HasDatabaseName("IX_User_LastLoginAt");
            
        builder.HasIndex(x => x.EmailConfirmed)
            .HasDatabaseName("IX_User_EmailConfirmed");

        // Composite index
        builder.HasIndex(x => new { x.OrganizationId, x.Status })
            .HasDatabaseName("IX_User_OrganizationId_Status")
            .HasFilter("[IsDeleted] = 0");

        // Relationships
        builder.HasOne(x => x.Organization)
            .WithMany(x => x.Users)
            .HasForeignKey(x => x.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasMany(x => x.UserRoles)
            .WithOne(x => x.User)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasMany(x => x.UserPermissions)
            .WithOne(x => x.User)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasMany(x => x.UserSessions)
            .WithOne(x => x.User)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Tenant isolation and soft delete query filter
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}