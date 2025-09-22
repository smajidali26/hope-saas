using Hope.Core.Common;

namespace Hope.Core.Entities;

/// <summary>
/// Room entity representing individual hotel rooms
/// </summary>
public class Room : AuditableEntity, IAggregateRoot
{
    private readonly List<IDomainEvent> _domainEvents = new();
    
    public string RoomNumber { get; set; } = string.Empty;
    public Guid HotelId { get; set; }
    public Guid RoomTypeId { get; set; }
    public int? Floor { get; set; }
    public string? Building { get; set; }
    public RoomStatus Status { get; set; } = RoomStatus.Available;
    public bool IsActive { get; set; } = true;
    public string? Notes { get; set; }
    public DateTime? LastCleanedAt { get; set; }
    public DateTime? LastMaintenanceAt { get; set; }
    public DateTime? NextMaintenanceAt { get; set; }
    public string? Features { get; set; }
    public RoomCondition Condition { get; set; } = RoomCondition.Good;
    public string? AccessibilityFeatures { get; set; }
    public string? ConnectingRooms { get; set; }
    public string? ViewType { get; set; }
    public bool IsSmokingAllowed { get; set; } = false;
    public string? WifiPassword { get; set; }
    public string? SafeCode { get; set; }
    public string? KeyCardNumber { get; set; }
    
    // Navigation properties
    public Hotel Hotel { get; set; } = null!;
    public RoomType RoomType { get; set; } = null!;
    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    public ICollection<MaintenanceRequest> MaintenanceRequests { get; set; } = new List<MaintenanceRequest>();

    // IAggregateRoot implementation
    public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();
    
    public void AddDomainEvent(IDomainEvent eventItem)
    {
        _domainEvents.Add(eventItem);
    }
    
    public void RemoveDomainEvent(IDomainEvent eventItem)
    {
        _domainEvents.Remove(eventItem);
    }
    
    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }
}