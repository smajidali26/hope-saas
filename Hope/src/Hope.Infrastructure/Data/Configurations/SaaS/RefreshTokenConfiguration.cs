using Hope.Core.Entities.SaaS;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hope.Infrastructure.Data.Configurations.SaaS;

/// <summary>
/// Entity configuration for RefreshToken
/// </summary>
public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("RefreshToken", "SaaS");

        builder.HasKey(x => x.Id);

        // Required properties
        builder.Property(x => x.UserId)
            .IsRequired();

        builder.Property(x => x.Token)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(x => x.ExpiresAt)
            .IsRequired()
            .HasColumnType("datetime2");

        builder.Property(x => x.IsRevoked)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(x => x.IpAddress)
            .IsRequired()
            .HasMaxLength(45); // IPv6 max length

        builder.Property(x => x.UserAgent)
            .IsRequired()
            .HasMaxLength(500);

        // Optional properties
        builder.Property(x => x.RevokedReason)
            .HasMaxLength(500);

        builder.Property(x => x.RevokedAt)
            .HasColumnType("datetime2");

        builder.Property(x => x.ReplacedByToken)
            .HasMaxLength(255);

        // Computed properties are ignored by EF
        builder.Ignore(x => x.IsExpired);
        builder.Ignore(x => x.IsActive);

        // Indexes
        builder.HasIndex(x => x.Token)
            .IsUnique()
            .HasDatabaseName("UQ_RefreshToken_Token");

        builder.HasIndex(x => x.UserId)
            .HasDatabaseName("IX_RefreshToken_UserId");

        builder.HasIndex(x => x.ExpiresAt)
            .HasDatabaseName("IX_RefreshToken_ExpiresAt");

        builder.HasIndex(x => x.IsRevoked)
            .HasDatabaseName("IX_RefreshToken_IsRevoked");

        builder.HasIndex(x => x.RevokedAt)
            .HasDatabaseName("IX_RefreshToken_RevokedAt")
            .HasFilter("[RevokedAt] IS NOT NULL");

        // Relationships
        builder.HasOne(x => x.User)
            .WithMany() // No navigation property from User to RefreshTokens
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.RevokedByUser)
            .WithMany()
            .HasForeignKey(x => x.RevokedByUserId)
            .OnDelete(DeleteBehavior.SetNull);

        // Soft delete query filter
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}