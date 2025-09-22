using Hope.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hope.Infrastructure.Data.Configurations.Core;

/// <summary>
/// Entity configuration for Staff
/// </summary>
public class StaffConfiguration : IEntityTypeConfiguration<Staff>
{
    public void Configure(EntityTypeBuilder<Staff> builder)
    {
        builder.ToTable("Staff", "Core");

        builder.HasKey(x => x.Id);
        
        // Required properties
        builder.Property(x => x.EmployeeNumber)
            .IsRequired()
            .HasMaxLength(50);
            
        builder.Property(x => x.FirstName)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(x => x.LastName)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(x => x.Email)
            .IsRequired()
            .HasMaxLength(320);
            
        builder.Property(x => x.PhoneNumber)
            .IsRequired()
            .HasMaxLength(50);
            
        builder.Property(x => x.HotelId)
            .IsRequired();
            
        builder.Property(x => x.DepartmentId)
            .IsRequired();
            
        builder.Property(x => x.Role)
            .IsRequired()
            .HasConversion<string>();
            
        builder.Property(x => x.Salary)
            .IsRequired()
            .HasColumnType("decimal(18,2)");
            
        builder.Property(x => x.HireDate)
            .IsRequired()
            .HasColumnType("date");
            
        builder.Property(x => x.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        // Unique constraints
        builder.HasIndex(x => x.EmployeeNumber)
            .IsUnique()
            .HasDatabaseName("UQ_Staff_EmployeeNumber")
            .HasFilter("[IsDeleted] = 0");
            
        builder.HasIndex(x => x.Email)
            .IsUnique()
            .HasDatabaseName("UQ_Staff_Email")
            .HasFilter("[IsDeleted] = 0");

        // Regular indexes
        builder.HasIndex(x => x.HotelId)
            .HasDatabaseName("IX_Staff_HotelId");
            
        builder.HasIndex(x => x.DepartmentId)
            .HasDatabaseName("IX_Staff_DepartmentId");
            
        builder.HasIndex(x => x.Role)
            .HasDatabaseName("IX_Staff_Role");
            
        builder.HasIndex(x => new { x.LastName, x.FirstName })
            .HasDatabaseName("IX_Staff_LastName_FirstName");
            
        builder.HasIndex(x => x.IsActive)
            .HasDatabaseName("IX_Staff_IsActive");
            
        builder.HasIndex(x => x.HireDate)
            .HasDatabaseName("IX_Staff_HireDate");

        // Relationships
        
        // Many-to-one: Staff -> Hotel
        builder.HasOne(s => s.Hotel)
            .WithMany() // No navigation property from Hotel to Staff
            .HasForeignKey(s => s.HotelId)
            .OnDelete(DeleteBehavior.Restrict);
            
        // Many-to-one: Staff -> Department (configured from Department side)
        // This relationship is already configured in DepartmentConfiguration
        
        // One-to-many: Staff -> WorkShifts
        builder.HasMany(s => s.WorkShifts)
            .WithOne(w => w.Staff)
            .HasForeignKey(w => w.StaffId)
            .OnDelete(DeleteBehavior.Cascade);
            
        // One-to-many: Staff -> AssignedMaintenanceRequests
        builder.HasMany(s => s.AssignedMaintenanceRequests)
            .WithOne(m => m.AssignedToStaff)
            .HasForeignKey(m => m.AssignedTo)
            .OnDelete(DeleteBehavior.SetNull);
            
        // One-to-many: Staff -> ReportedMaintenanceRequests
        builder.HasMany(s => s.ReportedMaintenanceRequests)
            .WithOne(m => m.ReportedByStaff)
            .HasForeignKey(m => m.ReportedBy)
            .OnDelete(DeleteBehavior.Restrict);

        // Soft delete query filter
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}