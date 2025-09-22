using Hope.Core.Entities.Analytics;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hope.Infrastructure.Data.Configurations.Analytics;

/// <summary>
/// Entity configuration for OccupancyAnalytics
/// </summary>
public class OccupancyAnalyticsConfiguration : IEntityTypeConfiguration<OccupancyAnalytics>
{
    public void Configure(EntityTypeBuilder<OccupancyAnalytics> builder)
    {
        builder.ToTable("OccupancyAnalytic", "Analytics");

        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.OccupancyRate)
            .HasColumnType("decimal(5,2)")
            .IsRequired();

        // FIXED: Added TimeSpan conversion for AverageStayDuration
        builder.Property(x => x.AverageStayDuration)
            .HasConversion(
                timespan => timespan.Ticks,
                ticks => new TimeSpan(ticks))
            .IsRequired();

        // Indexes
        builder.HasIndex(x => x.HotelId);
        builder.HasIndex(x => x.Date);

        // Relationships
        builder.HasOne(x => x.Hotel)
            .WithMany()
            .HasForeignKey(x => x.HotelId)
            .OnDelete(DeleteBehavior.Cascade);

        // Soft delete query filter
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}