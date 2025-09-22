using Hope.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hope.Infrastructure.Data.Configurations.Core;

/// <summary>
/// Entity configuration for Department
/// </summary>
public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
{
    public void Configure(EntityTypeBuilder<Department> builder)
    {
        builder.ToTable("Department", "Core");

        builder.HasKey(x => x.Id);
        
        // Required properties
        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(x => x.Description)
            .IsRequired()
            .HasMaxLength(500);
            
        builder.Property(x => x.ManagerId)
            .IsRequired();

        // Indexes
        builder.HasIndex(x => x.Name)
            .IsUnique()
            .HasDatabaseName("UQ_Department_Name")
            .HasFilter("[IsDeleted] = 0");
            
        builder.HasIndex(x => x.ManagerId)
            .HasDatabaseName("IX_Department_ManagerId");

        // Relationships
        
        // One-to-one: Department -> Manager (Staff)
        builder.HasOne(d => d.Manager)
            .WithMany() // A staff member can be a manager of multiple departments
            .HasForeignKey(d => d.ManagerId)
            .OnDelete(DeleteBehavior.Restrict);
            
        // One-to-many: Department -> Staff
        builder.HasMany(d => d.Staff)
            .WithOne(s => s.Department)
            .HasForeignKey(s => s.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        // Soft delete query filter
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}