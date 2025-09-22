using Hope.Core.Entities.Analytics;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hope.Infrastructure.Data.Configurations.Analytics;

/// <summary>
/// Entity configuration for GuestAnalytics
/// </summary>
public class GuestAnalyticsConfiguration : IEntityTypeConfiguration<GuestAnalytics>
{
    public void Configure(EntityTypeBuilder<GuestAnalytics> builder)
    {
        builder.ToTable("GuestAnalytic", "Analytics");

        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.TotalStays)
            .IsRequired();
        
        builder.Property(x => x.TotalSpent)
            .HasColumnType("decimal(18,2)")
            .IsRequired();
            
        builder.Property(x => x.AverageStayDuration)
            .HasColumnType("decimal(8,2)")
            .IsRequired();
            
        builder.Property(x => x.PreferredRoomType)
            .HasMaxLength(100);
            
        builder.Property(x => x.PreferredServices)
            .HasColumnType("nvarchar(max)"); // JSON
            
        builder.Property(x => x.SatisfactionScore)
            .HasColumnType("decimal(5,2)")
            .IsRequired();
            
        builder.Property(x => x.BehaviorPattern)
            .HasColumnType("nvarchar(max)"); // JSON

        // Indexes
        builder.HasIndex(x => x.GuestId).IsUnique();
        builder.HasIndex(x => x.LastAnalyzed);

        // Relationships
        builder.HasOne(x => x.Guest)
            .WithOne()
            .HasForeignKey<GuestAnalytics>(x => x.GuestId)
            .OnDelete(DeleteBehavior.Cascade);

        // Soft delete query filter
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}