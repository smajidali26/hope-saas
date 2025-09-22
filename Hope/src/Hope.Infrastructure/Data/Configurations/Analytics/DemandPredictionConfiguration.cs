using Hope.Core.Entities.Analytics;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hope.Infrastructure.Data.Configurations.Analytics;

/// <summary>
/// Entity configuration for DemandPrediction
/// </summary>
public class DemandPredictionConfiguration : IEntityTypeConfiguration<DemandPrediction>
{
    public void Configure(EntityTypeBuilder<DemandPrediction> builder)
    {
        builder.ToTable("DemandPrediction", "Analytics");

        builder.HasKey(x => x.Id);
        
        // FIXED: Added explicit decimal precision for missing properties
        builder.Property(x => x.PredictedRevenue)
            .HasColumnType("decimal(18,2)")
            .IsRequired();
            
        builder.Property(x => x.Confidence)
            .HasColumnType("decimal(5,4)")
            .IsRequired(); // Precision for confidence scores (0.0000 to 1.0000)
            
        builder.Property(x => x.Factors)
            .HasColumnType("nvarchar(max)"); // JSON

        // Indexes
        builder.HasIndex(x => x.HotelId);
        builder.HasIndex(x => x.PredictionDate);
        builder.HasIndex(x => x.TargetDate);
        builder.HasIndex(x => x.Confidence);

        // Relationships
        builder.HasOne(x => x.Hotel)
            .WithMany()
            .HasForeignKey(x => x.HotelId)
            .OnDelete(DeleteBehavior.Cascade);

        // Soft delete query filter
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}