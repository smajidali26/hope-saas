using Hope.Core.Common;

namespace Hope.Core.Entities;

/// <summary>
/// Core hotel entity representing a hotel property
/// </summary>
public class Hotel : TenantAuditableEntity, IAggregateRoot
{
    private readonly List<IDomainEvent> _domainEvents = new();
    
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string? State { get; set; }
    public string Country { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Website { get; set; }
    public int? StarRating { get; set; }
    public TimeSpan CheckInTime { get; set; } = new TimeSpan(15, 0, 0); // 15:00:00
    public TimeSpan CheckOutTime { get; set; } = new TimeSpan(11, 0, 0); // 11:00:00
    public string Currency { get; set; } = "USD";
    public string TimeZone { get; set; } = "UTC";
    public string Language { get; set; } = "en-US";
    public string? Amenities { get; set; }
    public string? Policies { get; set; }
    public bool IsActive { get; set; } = true;
    public string? Settings { get; set; }
        
    // Navigation properties
    public ICollection<Room> Rooms { get; set; } = new List<Room>();
    public ICollection<Staff> Staff { get; set; } = new List<Staff>();
    public ICollection<Service> Services { get; set; } = new List<Service>();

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