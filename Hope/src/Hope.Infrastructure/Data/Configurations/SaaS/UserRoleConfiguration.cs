using Hope.Core.Entities.SaaS;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hope.Infrastructure.Data.Configurations.SaaS;

/// <summary>
/// Entity configuration for UserRole
/// </summary>
public class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
{
    public void Configure(EntityTypeBuilder<UserRole> builder)
    {
        builder.ToTable("UserRole", "SaaS");

        builder.HasKey(x => x.Id);

        // Required properties
        builder.Property(x => x.UserId)
            .IsRequired();

        builder.Property(x => x.RoleId)
            .IsRequired();

        // Optional properties
        builder.Property(x => x.ExpiresAt)
            .HasColumnType("datetime2");

        // Composite unique index to prevent duplicate user-role assignments
        builder.HasIndex(x => new { x.UserId, x.RoleId })
            .IsUnique()
            .HasDatabaseName("UQ_UserRole_UserId_RoleId")
            .HasFilter("[IsDeleted] = 0");
        
        // Performance indexes
        builder.HasIndex(x => x.UserId)
            .HasDatabaseName("IX_UserRole_UserId");

        builder.HasIndex(x => x.RoleId)
            .HasDatabaseName("IX_UserRole_RoleId");

        builder.HasIndex(x => x.ExpiresAt)
            .HasDatabaseName("IX_UserRole_ExpiresAt")
            .HasFilter("[ExpiresAt] IS NOT NULL");

        // Relationships
        builder.HasOne(x => x.User)
            .WithMany(x => x.UserRoles)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Role)
            .WithMany(x => x.UserRoles)
            .HasForeignKey(x => x.RoleId)
            .OnDelete(DeleteBehavior.Cascade);

        // Soft delete query filter
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}