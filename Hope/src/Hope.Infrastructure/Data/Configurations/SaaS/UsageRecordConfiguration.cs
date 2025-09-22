using Hope.Core.Entities.SaaS;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hope.Infrastructure.Data.Configurations.SaaS;

/// <summary>
/// Entity configuration for UsageRecord
/// </summary>
public class UsageRecordConfiguration : IEntityTypeConfiguration<UsageRecord>
{
    public void Configure(EntityTypeBuilder<UsageRecord> builder)
    {
        builder.ToTable("UsageRecord", "SaaS");

        builder.HasKey(x => x.Id);
        
        // Required properties
        builder.Property(x => x.SubscriptionId)
            .IsRequired();
            
        builder.Property(x => x.MetricName)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(x => x.Quantity)
            .IsRequired();
            
        builder.Property(x => x.RecordedAt)
            .IsRequired()
            .HasColumnType("datetime2");

        // Optional properties
        builder.Property(x => x.Metadata)
            .HasColumnType("nvarchar(max)");

        // Indexes
        builder.HasIndex(x => x.SubscriptionId)
            .HasDatabaseName("IX_UsageRecord_SubscriptionId");
            
        builder.HasIndex(x => x.MetricName)
            .HasDatabaseName("IX_UsageRecord_MetricName");
            
        builder.HasIndex(x => x.RecordedAt)
            .HasDatabaseName("IX_UsageRecord_RecordedAt");
            
        builder.HasIndex(x => new { x.SubscriptionId, x.MetricName, x.RecordedAt })
            .HasDatabaseName("IX_UsageRecord_SubscriptionId_MetricName_RecordedAt");

        // Relationships
        builder.HasOne(x => x.Subscription)
            .WithMany(x => x.UsageRecords)
            .HasForeignKey(x => x.SubscriptionId)
            .OnDelete(DeleteBehavior.Cascade);

        // Soft delete query filter
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}