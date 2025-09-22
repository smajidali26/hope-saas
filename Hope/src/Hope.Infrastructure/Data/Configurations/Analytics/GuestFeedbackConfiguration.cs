using Hope.Core.Entities.Analytics;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hope.Infrastructure.Data.Configurations.Analytics;

/// <summary>
/// Entity configuration for GuestFeedback
/// </summary>
public class GuestFeedbackConfiguration : IEntityTypeConfiguration<GuestFeedback>
{
    public void Configure(EntityTypeBuilder<GuestFeedback> builder)
    {
        builder.ToTable("GuestFeedback", "Analytics");

        builder.HasKey(x => x.Id);
        
        // Rating properties with proper constraints
        builder.Property(x => x.OverallRating)
            .IsRequired();
            
        builder.Property(x => x.RoomRating)
            .IsRequired();
            
        builder.Property(x => x.ServiceRating)
            .IsRequired();
            
        builder.Property(x => x.StaffRating)
            .IsRequired();
            
        builder.Property(x => x.CleanlinessRating)
            .IsRequired();
            
        builder.Property(x => x.Comments)
            .HasMaxLength(2000);
            
        builder.Property(x => x.PositiveAspects)
            .HasMaxLength(1000);
            
        builder.Property(x => x.NegativeAspects)
            .HasMaxLength(1000);
            
        builder.Property(x => x.Sentiment)
            .HasConversion<string>()
            .HasMaxLength(20);

        // Indexes
        builder.HasIndex(x => x.ReservationId);
        builder.HasIndex(x => x.OverallRating);
        builder.HasIndex(x => x.SubmittedAt);
        builder.HasIndex(x => x.Sentiment);

        // Relationships
        builder.HasOne(x => x.Reservation)
            .WithMany()
            .HasForeignKey(x => x.ReservationId)
            .OnDelete(DeleteBehavior.Cascade);

        // Soft delete query filter
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}