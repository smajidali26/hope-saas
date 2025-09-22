using Hope.Core.Entities.Analytics;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hope.Infrastructure.Data.Configurations.Analytics;

/// <summary>
/// Entity configuration for SmartAlert
/// </summary>
public class SmartAlertConfiguration : IEntityTypeConfiguration<SmartAlert>
{
    public void Configure(EntityTypeBuilder<SmartAlert> builder)
    {
        builder.ToTable("SmartAlert", "Analytics");

        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Type)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);
            
        builder.Property(x => x.Severity)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(20);
            
        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(200);
            
        builder.Property(x => x.Message)
            .IsRequired()
            .HasMaxLength(1000);
            
        builder.Property(x => x.ActionRequired)
            .HasMaxLength(500);
            
        builder.Property(x => x.RelatedEntityId)
            .HasMaxLength(50);
            
        builder.Property(x => x.RelatedEntityType)
            .HasMaxLength(100);

        // Indexes
        builder.HasIndex(x => x.HotelId);
        builder.HasIndex(x => x.Type);
        builder.HasIndex(x => x.Severity);
        builder.HasIndex(x => x.IsResolved);
        builder.HasIndex(x => x.CreatedAt);

        // Relationships
        builder.HasOne(x => x.Hotel)
            .WithMany()
            .HasForeignKey(x => x.HotelId)
            .OnDelete(DeleteBehavior.Cascade);

        // Soft delete query filter
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}