using Hope.Core.Common;

namespace Hope.Core.Entities;

/// <summary>
/// Service entity representing hotel services
/// </summary>
public class Service : AuditableEntity
{
    public Guid HotelId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public ServiceCategory Category { get; set; }
    public decimal Price { get; set; } = 0;
    public string Currency { get; set; } = "USD";
    public int? DurationMinutes { get; set; }
    public bool AdvanceBookingRequired { get; set; } = false;
    public int MinAdvanceBookingHours { get; set; } = 0;
    public int? MaxAdvanceBookingDays { get; set; }
    public bool RequiresBooking { get; set; } = false;
    public bool IsActive { get; set; } = true;
    public bool IsAvailable24x7 { get; set; } = false;
    public string? AvailabilitySchedule { get; set; }
    public int? MaxSimultaneousBookings { get; set; }
    public string? CancellationPolicy { get; set; }
    public string? Instructions { get; set; }
    public string? Location { get; set; }
    public string? ContactInfo { get; set; }
    public string? Images { get; set; }
    public string? Tags { get; set; }
    public int SortOrder { get; set; } = 0;
    public string? SeasonalPricing { get; set; }
    
    // Navigation properties
    public Hotel Hotel { get; set; } = null!;
    public ICollection<ServiceOrder> ServiceOrders { get; set; } = new List<ServiceOrder>();
}