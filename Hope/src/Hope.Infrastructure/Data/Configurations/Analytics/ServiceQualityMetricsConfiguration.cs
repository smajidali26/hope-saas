using Hope.Core.Entities.Analytics;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hope.Infrastructure.Data.Configurations.Analytics;

/// <summary>
/// Entity configuration for ServiceQualityMetrics
/// </summary>
public class ServiceQualityMetricsConfiguration : IEntityTypeConfiguration<ServiceQualityMetrics>
{
    public void Configure(EntityTypeBuilder<ServiceQualityMetrics> builder)
    {
        builder.ToTable("ServiceQualityMetric", "Analytics");

        builder.HasKey(x => x.Id);
        
        // FIXED: Added explicit decimal precision for all rating properties
        builder.Property(x => x.AverageRating)
            .HasColumnType("decimal(3,2)")
            .IsRequired(); // 0.00 to 5.00
            
        builder.Property(x => x.RoomServiceRating)
            .HasColumnType("decimal(3,2)")
            .IsRequired();
            
        builder.Property(x => x.HousekeepingRating)
            .HasColumnType("decimal(3,2)")
            .IsRequired();
            
        builder.Property(x => x.FrontDeskRating)
            .HasColumnType("decimal(3,2)")
            .IsRequired();
            
        builder.Property(x => x.TopComplaints)
            .HasColumnType("nvarchar(max)"); // JSON
            
        builder.Property(x => x.TopPraises)
            .HasColumnType("nvarchar(max)"); // JSON

        // Indexes
        builder.HasIndex(x => x.HotelId);
        builder.HasIndex(x => x.Date);
        builder.HasIndex(x => x.AverageRating);

        // Relationships
        builder.HasOne(x => x.Hotel)
            .WithMany()
            .HasForeignKey(x => x.HotelId)
            .OnDelete(DeleteBehavior.Cascade);

        // Soft delete query filter
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}