using Hope.Core.Entities.Analytics;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hope.Infrastructure.Data.Configurations.Analytics;

/// <summary>
/// Entity configuration for InventoryTransaction
/// </summary>
public class InventoryTransactionConfiguration : IEntityTypeConfiguration<InventoryTransaction>
{
    public void Configure(EntityTypeBuilder<InventoryTransaction> builder)
    {
        builder.ToTable("InventoryTransaction", "Analytics");

        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Type)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);
            
        builder.Property(x => x.Reason)
            .HasMaxLength(500);

        // Indexes
        builder.HasIndex(x => x.InventoryItemId);
        builder.HasIndex(x => x.StaffId);
        builder.HasIndex(x => x.TransactionDate);
        builder.HasIndex(x => x.Type);

        // Relationships
        builder.HasOne(x => x.InventoryItem)
            .WithMany(x => x.Transactions)
            .HasForeignKey(x => x.InventoryItemId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasOne(x => x.Staff)
            .WithMany()
            .HasForeignKey(x => x.StaffId)
            .OnDelete(DeleteBehavior.SetNull);

        // Soft delete query filter
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}