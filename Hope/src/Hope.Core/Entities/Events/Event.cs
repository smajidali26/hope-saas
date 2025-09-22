using Hope.Core.Common;
using Hope.Core.Common.DomainEvents;

namespace Hope.Core.Entities.Events;

/// <summary>
/// Event entity for managing hotel events and conferences with enhanced business logic
/// </summary>
public class Event : TenantAuditableEntity, IAggregateRoot
{
    private readonly List<IDomainEvent> _domainEvents = new();

    public string EventNumber { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid HotelId { get; set; }
    public Guid EventSpaceId { get; set; }
    public Guid OrganizerId { get; set; } // Can be a guest or external contact
    public EventType Type { get; set; }
    public DateTime StartDateTime { get; set; }
    public DateTime EndDateTime { get; set; }
    public int ExpectedAttendees { get; set; }
    public int ActualAttendees { get; set; }
    public EventStatus Status { get; set; }
    public decimal BasePrice { get; set; }
    public decimal ServiceCharges { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TotalCost { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal OutstandingAmount => TotalCost - PaidAmount;
    public string SpecialRequirements { get; set; } = string.Empty;
    public string CateringRequirements { get; set; } = string.Empty;
    public string TechnicalRequirements { get; set; } = string.Empty;
    public string ContactPersonName { get; set; } = string.Empty;
    public string ContactPersonEmail { get; set; } = string.Empty;
    public string ContactPersonPhone { get; set; } = string.Empty;
    public DateTime? SetupStartTime { get; set; }
    public DateTime? TeardownEndTime { get; set; }
    public string InternalNotes { get; set; } = string.Empty;
    public string ContractTerms { get; set; } = string.Empty;
    public bool RequiresSecurityClearance { get; set; }
    public string CancellationReason { get; set; } = string.Empty;
    public DateTime? CancelledAt { get; set; }
    public Guid? CancelledByUserId { get; set; }

    // Navigation properties
    public Hotel Hotel { get; set; } = null!;
    public EventSpace EventSpace { get; set; } = null!;
    public Guest Organizer { get; set; } = null!;
    public ICollection<EventService> EventServices { get; set; } = new List<EventService>();
    public ICollection<EventAttendee> Attendees { get; set; } = new List<EventAttendee>();
    public ICollection<EventEquipment> Equipment { get; set; } = new List<EventEquipment>();
    public ICollection<EventPayment> Payments { get; set; } = new List<EventPayment>();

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
    public void ConfirmEvent()
    {
        if (Status != EventStatus.Planned)
            throw new InvalidOperationException("Only planned events can be confirmed");

        Status = EventStatus.Confirmed;
        AddDomainEvent(new EventConfirmedEvent(Id, EventNumber, Name, StartDateTime, EndDateTime));
    }

    public void StartEvent()
    {
        if (Status != EventStatus.Confirmed)
            throw new InvalidOperationException("Only confirmed events can be started");

        Status = EventStatus.InProgress;
        AddDomainEvent(new EventStartedEvent(Id, EventNumber, Name, DateTime.UtcNow));
    }

    public void CompleteEvent(int actualAttendees)
    {
        if (Status != EventStatus.InProgress)
            throw new InvalidOperationException("Only in-progress events can be completed");

        ActualAttendees = actualAttendees;
        Status = EventStatus.Completed;
        AddDomainEvent(new EventCompletedEvent(Id, EventNumber, Name, ExpectedAttendees, ActualAttendees));
    }

    public void CancelEvent(string reason, Guid cancelledByUserId)
    {
        if (Status == EventStatus.Completed)
            throw new InvalidOperationException("Completed events cannot be cancelled");

        Status = EventStatus.Cancelled;
        CancellationReason = reason;
        CancelledAt = DateTime.UtcNow;
        CancelledByUserId = cancelledByUserId;
        AddDomainEvent(new EventCancelledEvent(Id, EventNumber, Name, reason, cancelledByUserId));
    }

    public void UpdateTotalCost()
    {
        ServiceCharges = EventServices.Sum(s => s.TotalPrice);
        TotalCost = BasePrice + ServiceCharges + TaxAmount;
    }

    public void AddPayment(decimal amount, string paymentMethod, string reference)
    {
        PaidAmount += amount;
        AddDomainEvent(new EventPaymentReceivedEvent(Id, amount, paymentMethod, reference));
    }

    public bool IsConflictingWith(DateTime startTime, DateTime endTime)
    {
        // Include setup and teardown times in conflict checking
        var eventStart = SetupStartTime ?? StartDateTime;
        var eventEnd = TeardownEndTime ?? EndDateTime;

        return !(endTime <= eventStart || startTime >= eventEnd);
    }

    public TimeSpan Duration => EndDateTime - StartDateTime;

    public TimeSpan TotalDuration => (TeardownEndTime ?? EndDateTime) - (SetupStartTime ?? StartDateTime);

    public bool IsMultiDay => StartDateTime.Date != EndDateTime.Date;

    public bool RequiresAdvanceSetup => SetupStartTime.HasValue && SetupStartTime < StartDateTime;

    public bool RequiresExtendedTeardown => TeardownEndTime.HasValue && TeardownEndTime > EndDateTime;
}