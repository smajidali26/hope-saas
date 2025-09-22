using Hope.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hope.Infrastructure.Data.Configurations.Core;

/// <summary>
/// Entity configuration for WorkShift
/// </summary>
public class WorkShiftConfiguration : IEntityTypeConfiguration<WorkShift>
{
    public void Configure(EntityTypeBuilder<WorkShift> builder)
    {
        builder.ToTable("WorkShift", "Core");

        builder.HasKey(x => x.Id);
        
        // Required properties
        builder.Property(x => x.StaffId)
            .IsRequired();
            
        builder.Property(x => x.StartTime)
            .IsRequired()
            .HasColumnType("datetime2");
            
        builder.Property(x => x.EndTime)
            .IsRequired()
            .HasColumnType("datetime2");
            
        builder.Property(x => x.ShiftType)
            .IsRequired()
            .HasConversion<string>();
            
        builder.Property(x => x.Notes)
            .IsRequired()
            .HasMaxLength(1000)
            .HasDefaultValue("");

        // Indexes
        builder.HasIndex(x => x.StaffId)
            .HasDatabaseName("IX_WorkShift_StaffId");
            
        builder.HasIndex(x => x.StartTime)
            .HasDatabaseName("IX_WorkShift_StartTime");
            
        builder.HasIndex(x => x.ShiftType)
            .HasDatabaseName("IX_WorkShift_ShiftType");
            
        builder.HasIndex(x => new { x.StaffId, x.StartTime })
            .HasDatabaseName("IX_WorkShift_StaffId_StartTime");

        // Relationships
        
        // Many-to-one: WorkShift -> Staff
        // This relationship is configured from Staff side

        // Soft delete query filter
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}