using Hope.Core.Entities.Analytics;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hope.Infrastructure.Data.Configurations.Analytics;

/// <summary>
/// Entity configuration for RevenueAnalytics
/// </summary>
public class RevenueAnalyticsConfiguration : IEntityTypeConfiguration<RevenueAnalytics>
{
    public void Configure(EntityTypeBuilder<RevenueAnalytics> builder)
    {
        builder.ToTable("RevenueAnalytic", "Analytics");

        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.RoomRevenue)
            .HasColumnType("decimal(18,2)")
            .IsRequired();
            
        builder.Property(x => x.ServiceRevenue)
            .HasColumnType("decimal(18,2)")
            .IsRequired();
            
        builder.Property(x => x.TotalRevenue)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        // FIXED: Added explicit decimal precision for missing properties
        builder.Property(x => x.AverageRoomRate)
            .HasColumnType("decimal(18,2)")
            .IsRequired();
            
        builder.Property(x => x.RevenuePAR)
            .HasColumnType("decimal(18,2)")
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