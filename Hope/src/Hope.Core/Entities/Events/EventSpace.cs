using Hope.Core.Common;
using Hope.Core.Common.DomainEvents;

namespace Hope.Core.Entities.Events;

/// <summary>
/// Event space entity representing conference and meeting facilities with enhanced capabilities
/// </summary>
public class EventSpace : TenantAuditableEntity, IAggregateRoot
{
    private readonly List<IDomainEvent> _domainEvents = new();

    public Guid HotelId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int MaxCapacity { get; set; }
    public int ComfortableCapacity { get; set; }
    public decimal AreaSquareMeters { get; set; }
    public decimal CeilingHeight { get; set; }
    public EventSpaceType Type { get; set; }
    public string AvailableEquipment { get; set; } = string.Empty; // JSON list of available equipment
    public decimal HourlyRate { get; set; }
    public decimal DailyRate { get; set; }
    public decimal WeeklyRate { get; set; }
    public decimal BasePrice { get; set; } // Add this for pricing calculations
    public decimal CleaningFee { get; set; }
    public decimal SecurityDeposit { get; set; }
    public bool IsActive { get; set; }
    public bool IsAccessible { get; set; } // Add this for accessibility checks
    public string Location { get; set; } = string.Empty; // Floor, wing, etc.
    public string AccessInstructions { get; set; } = string.Empty;
    public string SetupRequirements { get; set; } = string.Empty;
    public string SafetyInstructions { get; set; } = string.Empty;
    public bool HasNaturalLight { get; set; }
    public bool HasAirConditioning { get; set; }
    public bool HasWifi { get; set; }
    public bool HasParkingAccess { get; set; }
    public bool IsWheelchairAccessible { get; set; }
    public bool AllowsCatering { get; set; }
    public bool AllowsAlcohol { get; set; }
    public string LayoutOptions { get; set; } = string.Empty; // JSON array of possible layouts
    public string Images { get; set; } = string.Empty; // JSON array of image URLs
    public int MinBookingHours { get; set; } = 1;
    public int MaxBookingDays { get; set; } = 30;
    public TimeSpan AdvanceBookingRequired { get; set; } = TimeSpan.FromDays(1);
    public TimeSpan CancellationNoticeRequired { get; set; } = TimeSpan.FromHours(24);

    // Navigation properties
    public Hotel Hotel { get; set; } = null!;
    public ICollection<Event> Events { get; set; } = new List<Event>();
    public ICollection<EventSpaceEquipment> Equipment { get; set; } = new List<EventSpaceEquipment>();
    public ICollection<EventSpaceUnavailability> UnavailablePeriods { get; set; } = new List<EventSpaceUnavailability>();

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

    // Business logic methods
    public bool IsAvailable(DateTime startDateTime, DateTime endDateTime, Guid? excludeEventId = null)
    {
        if (!IsActive)
            return false;

        // Check for conflicting events
        var conflictingEvents = Events.Where(e => 
            e.Status != EventStatus.Cancelled && 
            (excludeEventId == null || e.Id != excludeEventId) &&
            e.IsConflictingWith(startDateTime, endDateTime));

        if (conflictingEvents.Any())
            return false;

        // Check for unavailable periods
        var conflictingUnavailability = UnavailablePeriods.Where(u =>
            u.IsActive &&
            u.StartDateTime < endDateTime &&
            u.EndDateTime > startDateTime);

        return !conflictingUnavailability.Any();
    }

    public decimal CalculateRentalCost(DateTime startDateTime, DateTime endDateTime, bool includeCleaningFee = true)
    {
        var duration = endDateTime - startDateTime;
        var totalHours = (decimal)duration.TotalHours;
        var totalDays = (decimal)duration.TotalDays;

        decimal baseCost;

        if (totalDays >= 7 && WeeklyRate > 0)
        {
            var weeks = Math.Ceiling(totalDays / 7);
            baseCost = weeks * WeeklyRate;
        }
        else if (totalDays >= 1 && DailyRate > 0)
        {
            var days = Math.Ceiling(totalDays);
            baseCost = days * DailyRate;
        }
        else
        {
            var hours = Math.Ceiling(totalHours);
            baseCost = hours * HourlyRate;
        }

        return baseCost + (includeCleaningFee ? CleaningFee : 0);
    }

    public bool CanAccommodate(int attendeeCount)
    {
        return attendeeCount <= MaxCapacity;
    }

    public bool IsComfortableFor(int attendeeCount)
    {
        return attendeeCount <= ComfortableCapacity;
    }

    public void AddUnavailablePeriod(DateTime startDateTime, DateTime endDateTime, string reason, UnavailabilityType type)
    {
        var unavailability = new EventSpaceUnavailability
        {
            EventSpaceId = Id,
            StartDateTime = startDateTime,
            EndDateTime = endDateTime,
            Reason = reason,
            Type = type,
            IsActive = true
        };

        UnavailablePeriods.Add(unavailability);
        AddDomainEvent(new EventSpaceUnavailabilityAddedEvent(Id, Name, startDateTime, endDateTime, reason));
    }

    public void Deactivate(string reason)
    {
        IsActive = false;
        AddDomainEvent(new EventSpaceDeactivatedEvent(Id, Name, reason));
    }

    public void Activate()
    {
        IsActive = true;
        AddDomainEvent(new EventSpaceActivatedEvent(Id, Name));
    }

    public bool MeetsMinimumBookingRequirement(DateTime startDateTime, DateTime endDateTime)
    {
        var duration = endDateTime - startDateTime;
        return duration.TotalHours >= MinBookingHours;
    }

    public bool WithinMaximumBookingLimit(DateTime startDateTime, DateTime endDateTime)
    {
        var duration = endDateTime - startDateTime;
        return duration.TotalDays <= MaxBookingDays;
    }

    public bool HasSufficientAdvanceNotice(DateTime bookingDateTime, DateTime startDateTime)
    {
        var timeDifference = startDateTime - bookingDateTime;
        return timeDifference >= AdvanceBookingRequired;
    }
}