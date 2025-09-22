using Hope.Core.Common;

namespace Hope.Core.Entities;

/// <summary>
/// Reservation entity for managing hotel bookings
/// </summary>
public class Reservation : AuditableEntity, IAggregateRoot
{
    private readonly List<IDomainEvent> _domainEvents = new();
    
    public string ReservationNumber { get; set; } = string.Empty;
    public Guid GuestId { get; set; }
    public Guid RoomId { get; set; }
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
    public DateTime ActualCheckInTime { get; set; }
    public DateTime ActualCheckOutTime { get; set; }
    public ReservationStatus Status { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public int NumberOfGuests { get; set; }
    public string SpecialRequests { get; set; } = string.Empty;
    
    // Navigation properties
    public Guest Guest { get; set; } = null!;
    public Room Room { get; set; } = null!;
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    public ICollection<ServiceOrder> ServiceOrders { get; set; } = new List<ServiceOrder>();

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