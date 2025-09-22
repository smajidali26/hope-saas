using Hope.Core.Entities.Analytics;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hope.Infrastructure.Data.Configurations.Analytics;

/// <summary>
/// Entity configuration for PricingRecommendation
/// </summary>
public class PricingRecommendationConfiguration : IEntityTypeConfiguration<PricingRecommendation>
{
    public void Configure(EntityTypeBuilder<PricingRecommendation> builder)
    {
        builder.ToTable("PricingRecommendation", "Analytics");

        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.RecommendedPrice)
            .HasColumnType("decimal(18,2)")
            .IsRequired();
            
        builder.Property(x => x.CurrentPrice)
            .HasColumnType("decimal(18,2)")
            .IsRequired();
            
        builder.Property(x => x.PriceChangePercentage)
            .HasColumnType("decimal(8,2)")
            .IsRequired();
            
        builder.Property(x => x.Reasoning)
            .HasMaxLength(1000);
            
        builder.Property(x => x.ExpectedRevenueLift)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        // Indexes
        builder.HasIndex(x => x.RoomTypeId);
        builder.HasIndex(x => x.Date);
        builder.HasIndex(x => x.IsApplied);

        // Relationships
        builder.HasOne(x => x.RoomType)
            .WithMany()
            .HasForeignKey(x => x.RoomTypeId)
            .OnDelete(DeleteBehavior.Cascade);

        // Soft delete query filter
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}