using Hope.Core.Common;

namespace Hope.Core.Entities;

/// <summary>
/// Maintenance request entity for facility management
/// </summary>
public class MaintenanceRequest : AuditableEntity
{
    public Guid HotelId { get; set; }
    public string RequestNumber { get; set; } = string.Empty;
    public Guid? RoomId { get; set; }
    public string Location { get; set; } = string.Empty;
    public MaintenanceRequestType RequestType { get; set; }
    public MaintenancePriority Priority { get; set; } = MaintenancePriority.Medium;
    public MaintenanceStatus Status { get; set; } = MaintenanceStatus.Reported;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid ReportedBy { get; set; }
    public DateTime ReportedAt { get; set; } = DateTime.UtcNow;
    public Guid? AssignedTo { get; set; }
    public DateTime? AssignedAt { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public decimal? EstimatedCost { get; set; }
    public decimal? ActualCost { get; set; }
    public int? EstimatedDuration { get; set; } // in minutes
    public int? ActualDuration { get; set; } // in minutes
    public string? WorkPerformed { get; set; }
    public string? PartsUsed { get; set; }
    public string? Vendor { get; set; }
    public string? VendorContact { get; set; }
    public string? WarrantyInfo { get; set; }
    public string? Images { get; set; } // JSON or comma-separated URLs
    public string? CompletionNotes { get; set; }
    public int? QualityRating { get; set; } // 1-5 rating
    public bool FollowUpRequired { get; set; } = false;
    public DateTime? FollowUpDate { get; set; }
    public string? FollowUpNotes { get; set; }
    public DateTime? CancelledAt { get; set; }
    public string? CancellationReason { get; set; }
    public Guid? CancelledBy { get; set; }
    public bool IsEmergency { get; set; } = false;
    public bool AffectsGuestExperience { get; set; } = false;
    public bool RecurringIssue { get; set; } = false;
    public bool PreventiveMaintenance { get; set; } = false;
    
    // Navigation properties
    public Hotel Hotel { get; set; } = null!;
    public Room? Room { get; set; }
    public Staff ReportedByStaff { get; set; } = null!;
    public Staff? AssignedToStaff { get; set; }

    // Backward compatibility properties (marked as obsolete)
    [Obsolete("Use AssignedTo instead")]
    public Guid? AssignedStaffId 
    { 
        get => AssignedTo; 
        set => AssignedTo = value; 
    }

    [Obsolete("Use ReportedAt instead")]
    public DateTime ReportedDate 
    { 
        get => ReportedAt; 
        set => ReportedAt = value; 
    }

    [Obsolete("Use CompletedAt instead")]
    public DateTime? CompletedDate 
    { 
        get => CompletedAt; 
        set => CompletedAt = value; 
    }

    [Obsolete("Use ActualCost instead")]
    public decimal? Cost 
    { 
        get => ActualCost; 
        set => ActualCost = value; 
    }

    [Obsolete("Use CompletionNotes instead")]
    public string Notes 
    { 
        get => CompletionNotes ?? string.Empty; 
        set => CompletionNotes = value; 
    }

    [Obsolete("Use AssignedToStaff instead")]
    public Staff? AssignedStaff => AssignedToStaff;
}