using Hope.Core.Entities.Analytics;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hope.Infrastructure.Data.Configurations.Analytics;

/// <summary>
/// Entity configuration for OperationalMetrics
/// </summary>
public class OperationalMetricsConfiguration : IEntityTypeConfiguration<OperationalMetrics>
{
    public void Configure(EntityTypeBuilder<OperationalMetrics> builder)
    {
        builder.ToTable("OperationalMetric", "Analytics");

        builder.HasKey(x => x.Id);
        
        // FIXED: Added explicit decimal precision for StaffEfficiencyScore
        builder.Property(x => x.StaffEfficiencyScore)
            .HasColumnType("decimal(5,2)")
            .IsRequired(); // 0.00 to 100.00
            
        // FIXED: Added TimeSpan conversions for all time-related properties
        builder.Property(x => x.AverageCheckInTime)
            .HasConversion(
                timespan => timespan.Ticks,
                ticks => new TimeSpan(ticks))
            .IsRequired();
            
        builder.Property(x => x.AverageCheckOutTime)
            .HasConversion(
                timespan => timespan.Ticks,
                ticks => new TimeSpan(ticks))
            .IsRequired();
            
        builder.Property(x => x.AverageRoomCleaningTime)
            .HasConversion(
                timespan => timespan.Ticks,
                ticks => new TimeSpan(ticks))
            .IsRequired();
            
        builder.Property(x => x.AverageMaintenanceResponseTime)
            .HasConversion(
                timespan => timespan.Ticks,
                ticks => new TimeSpan(ticks))
            .IsRequired();
            
        builder.Property(x => x.AverageComplaintResolutionTime)
            .HasConversion(
                timespan => timespan.Ticks,
                ticks => new TimeSpan(ticks))
            .IsRequired();

        // Indexes
        builder.HasIndex(x => x.HotelId);
        builder.HasIndex(x => x.Date);
        builder.HasIndex(x => x.StaffEfficiencyScore);

        // Relationships
        builder.HasOne(x => x.Hotel)
            .WithMany()
            .HasForeignKey(x => x.HotelId)
            .OnDelete(DeleteBehavior.Cascade);

        // Soft delete query filter
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}