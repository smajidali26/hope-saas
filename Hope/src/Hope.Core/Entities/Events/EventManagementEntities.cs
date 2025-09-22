using Hope.Core.Common;

namespace Hope.Core.Entities.Events;

/// <summary>
/// Event equipment entity for tracking equipment used in events
/// </summary>
public class EventEquipment : AuditableEntity
{
    public Guid EventId { get; set; }
    public Guid EventSpaceEquipmentId { get; set; }
    public string EquipmentName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal RentalCost { get; set; }
    public EventEquipmentStatus Status { get; set; }
    public DateTime? DeliveredAt { get; set; }
    public DateTime? PickedUpAt { get; set; }
    public string Condition { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public bool RequiresSetup { get; set; }
    public bool RequiresTechnician { get; set; }
    public string TechnicianNotes { get; set; } = string.Empty;
    
    // Navigation properties
    public Event Event { get; set; } = null!;
    public EventSpaceEquipment Equipment { get; set; } = null!;
}

/// <summary>
/// Event payment entity for tracking payments related to events
/// </summary>
public class EventPayment : AuditableEntity
{
    public Guid EventId { get; set; }
    public decimal Amount { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public string Reference { get; set; } = string.Empty;
    public string TransactionId { get; set; } = string.Empty;
    public PaymentStatus Status { get; set; }
    public DateTime PaymentDate { get; set; }
    public string Notes { get; set; } = string.Empty;
    public bool IsRefund { get; set; }
    public Guid? RefundForPaymentId { get; set; }
    public string ProcessedBy { get; set; } = string.Empty;
    
    // Navigation properties
    public Event Event { get; set; } = null!;
    public EventPayment? RefundForPayment { get; set; }
}

/// <summary>
/// Event space equipment entity for managing equipment available in event spaces
/// </summary>
public class EventSpaceEquipment : AuditableEntity
{
    public Guid EventSpaceId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int QuantityAvailable { get; set; }
    public decimal DailyRentalRate { get; set; }
    public decimal HourlyRentalRate { get; set; }
    public bool IsIncludedInBasePrice { get; set; }
    public bool RequiresSetup { get; set; }
    public bool RequiresTechnician { get; set; }
    public string SetupInstructions { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public string Specifications { get; set; } = string.Empty;
    public string MaintenanceNotes { get; set; } = string.Empty;
    public DateTime? LastMaintenanceDate { get; set; }
    public DateTime? NextMaintenanceDate { get; set; }
    
    // Navigation properties
    public EventSpace EventSpace { get; set; } = null!;
    public ICollection<EventEquipment> EventEquipments { get; set; } = new List<EventEquipment>();
}

/// <summary>
/// Event space unavailability entity for tracking when spaces are not available
/// </summary>
public class EventSpaceUnavailability : AuditableEntity
{
    public Guid EventSpaceId { get; set; }
    public DateTime StartDateTime { get; set; }
    public DateTime EndDateTime { get; set; }
    public string Reason { get; set; } = string.Empty;
    public UnavailabilityType Type { get; set; }
    public bool IsActive { get; set; }
    public string Notes { get; set; } = string.Empty;
    public Guid? CreatedByUserId { get; set; }
    
    // Navigation properties
    public EventSpace EventSpace { get; set; } = null!;
}

/// <summary>
/// Enumeration for event equipment status
/// </summary>
public enum EventEquipmentStatus
{
    Reserved,
    Delivered,
    Setup,
    InUse,
    TeardownComplete,
    PickedUp,
    Returned,
    Damaged,
    Lost
}

/// <summary>
/// Enumeration for event service status
/// </summary>
public enum EventServiceStatus
{
    Pending,
    Confirmed,
    InProgress,
    Completed,
    Cancelled,
    OnHold
}

/// <summary>
/// Enumeration for unavailability types
/// </summary>
public enum UnavailabilityType
{
    Maintenance,
    Renovation,
    PrivateEvent,
    StaffTraining,
    Emergency,
    Other
}