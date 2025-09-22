using Hope.Core.Entities.Analytics;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hope.Infrastructure.Data.Configurations.Analytics;

/// <summary>
/// Entity configuration for InventoryItem
/// </summary>
public class InventoryItemConfiguration : IEntityTypeConfiguration<InventoryItem>
{
    public void Configure(EntityTypeBuilder<InventoryItem> builder)
    {
        builder.ToTable("InventoryItem", "Analytics");

        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(200);
            
        builder.Property(x => x.Category)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(x => x.SKU)
            .IsRequired()
            .HasMaxLength(50);
            
        // FIXED: Added explicit decimal precision for UnitCost
        builder.Property(x => x.UnitCost)
            .HasColumnType("decimal(18,2)")
            .IsRequired();
            
        builder.Property(x => x.Supplier)
            .HasMaxLength(200);

        // Indexes
        builder.HasIndex(x => x.HotelId);
        builder.HasIndex(x => x.SKU).IsUnique();
        builder.HasIndex(x => x.Category);
        builder.HasIndex(x => x.CurrentStock);

        // Relationships
        builder.HasOne(x => x.Hotel)
            .WithMany()
            .HasForeignKey(x => x.HotelId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasMany(x => x.Transactions)
            .WithOne(x => x.InventoryItem)
            .HasForeignKey(x => x.InventoryItemId)
            .OnDelete(DeleteBehavior.Cascade);

        // Soft delete query filter
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}