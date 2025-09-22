using Hope.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hope.Infrastructure.Data.Configurations.Core;

/// <summary>
/// Entity configuration for MaintenanceRequest
/// </summary>
public class MaintenanceRequestConfiguration : IEntityTypeConfiguration<MaintenanceRequest>
{
    public void Configure(EntityTypeBuilder<MaintenanceRequest> builder)
    {
        builder.ToTable("MaintenanceRequest", "Core");

        builder.HasKey(x => x.Id);
        
        // Required properties
        builder.Property(x => x.HotelId)
            .IsRequired();
            
        builder.Property(x => x.RequestNumber)
            .IsRequired()
            .HasMaxLength(50);
            
        builder.Property(x => x.Location)
            .IsRequired()
            .HasMaxLength(200);
            
        builder.Property(x => x.RequestType)
            .IsRequired()
            .HasConversion<string>();
            
        builder.Property(x => x.Priority)
            .IsRequired()
            .HasConversion<string>()
            .HasDefaultValue(MaintenancePriority.Medium);
            
        builder.Property(x => x.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasDefaultValue(MaintenanceStatus.Reported);
            
        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(200);
            
        builder.Property(x => x.Description)
            .IsRequired()
            .HasMaxLength(2000);
            
        builder.Property(x => x.ReportedBy)
            .IsRequired();
            
        builder.Property(x => x.ReportedAt)
            .IsRequired()
            .HasColumnType("datetime2")
            .HasDefaultValueSql("GETUTCDATE()");

        // Optional properties
        builder.Property(x => x.RoomId)
            .IsRequired(false);
            
        builder.Property(x => x.AssignedTo)
            .IsRequired(false);
            
        builder.Property(x => x.AssignedAt)
            .HasColumnType("datetime2");
            
        builder.Property(x => x.StartedAt)
            .HasColumnType("datetime2");
            
        builder.Property(x => x.CompletedAt)
            .HasColumnType("datetime2");
            
        builder.Property(x => x.EstimatedCost)
            .HasColumnType("decimal(18,2)");
            
        builder.Property(x => x.ActualCost)
            .HasColumnType("decimal(18,2)");
            
        builder.Property(x => x.WorkPerformed)
            .HasMaxLength(2000);
            
        builder.Property(x => x.PartsUsed)
            .HasMaxLength(1000);
            
        builder.Property(x => x.Vendor)
            .HasMaxLength(200);
            
        builder.Property(x => x.VendorContact)
            .HasMaxLength(200);
            
        builder.Property(x => x.WarrantyInfo)
            .HasMaxLength(500);
            
        builder.Property(x => x.Images)
            .HasColumnType("nvarchar(max)");
            
        builder.Property(x => x.CompletionNotes)
            .HasMaxLength(2000);
            
        builder.Property(x => x.CancellationReason)
            .HasMaxLength(500);
            
        builder.Property(x => x.CancelledAt)
            .HasColumnType("datetime2");
            
        builder.Property(x => x.CancelledBy)
            .IsRequired(false);
            
        builder.Property(x => x.FollowUpDate)
            .HasColumnType("datetime2");
            
        builder.Property(x => x.FollowUpNotes)
            .HasMaxLength(1000);

        // Boolean properties with defaults
        builder.Property(x => x.FollowUpRequired)
            .IsRequired()
            .HasDefaultValue(false);
            
        builder.Property(x => x.IsEmergency)
            .IsRequired()
            .HasDefaultValue(false);
            
        builder.Property(x => x.AffectsGuestExperience)
            .IsRequired()
            .HasDefaultValue(false);
            
        builder.Property(x => x.RecurringIssue)
            .IsRequired()
            .HasDefaultValue(false);
            
        builder.Property(x => x.PreventiveMaintenance)
            .IsRequired()
            .HasDefaultValue(false);

        // Ignore obsolete properties
        builder.Ignore(x => x.AssignedStaffId);
        builder.Ignore(x => x.ReportedDate);
        builder.Ignore(x => x.CompletedDate);
        builder.Ignore(x => x.Cost);
        builder.Ignore(x => x.Notes);
        builder.Ignore(x => x.AssignedStaff);

        // Unique constraints
        builder.HasIndex(x => x.RequestNumber)
            .IsUnique()
            .HasDatabaseName("UQ_MaintenanceRequest_RequestNumber")
            .HasFilter("[IsDeleted] = 0");

        // Regular indexes
        builder.HasIndex(x => x.HotelId)
            .HasDatabaseName("IX_MaintenanceRequest_HotelId");
            
        builder.HasIndex(x => x.RoomId)
            .HasDatabaseName("IX_MaintenanceRequest_RoomId");
            
        builder.HasIndex(x => x.RequestType)
            .HasDatabaseName("IX_MaintenanceRequest_RequestType");
            
        builder.HasIndex(x => x.Status)
            .HasDatabaseName("IX_MaintenanceRequest_Status");
            
        builder.HasIndex(x => x.Priority)
            .HasDatabaseName("IX_MaintenanceRequest_Priority");
            
        builder.HasIndex(x => x.ReportedBy)
            .HasDatabaseName("IX_MaintenanceRequest_ReportedBy");
            
        builder.HasIndex(x => x.AssignedTo)
            .HasDatabaseName("IX_MaintenanceRequest_AssignedTo");
            
        builder.HasIndex(x => x.ReportedAt)
            .HasDatabaseName("IX_MaintenanceRequest_ReportedAt");
            
        builder.HasIndex(x => x.IsEmergency)
            .HasDatabaseName("IX_MaintenanceRequest_IsEmergency");
            
        builder.HasIndex(x => x.AffectsGuestExperience)
            .HasDatabaseName("IX_MaintenanceRequest_AffectsGuestExperience");

        // Relationships
        
        // Many-to-one: MaintenanceRequest -> Hotel
        builder.HasOne(m => m.Hotel)
            .WithMany() // No navigation property from Hotel to MaintenanceRequests
            .HasForeignKey(m => m.HotelId)
            .OnDelete(DeleteBehavior.Restrict);
            
        // Many-to-one: MaintenanceRequest -> Room (optional)
        builder.HasOne(m => m.Room)
            .WithMany() // No navigation property from Room to MaintenanceRequests
            .HasForeignKey(m => m.RoomId)
            .OnDelete(DeleteBehavior.SetNull);
            
        // Many-to-one: MaintenanceRequest -> ReportedByStaff
        // This relationship is configured from Staff side
        
        // Many-to-one: MaintenanceRequest -> AssignedToStaff (optional)
        // This relationship is configured from Staff side

        // Soft delete query filter
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}