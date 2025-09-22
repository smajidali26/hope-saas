using Hope.Core.Common;

namespace Hope.Core.Common.DomainEvents;

/// <summary>
/// Domain event fired when an event is created
/// </summary>
public class EventCreatedEvent : DomainEvent
{
    public EventCreatedEvent(Guid eventEntityId, string eventNumber, string eventName, Guid eventSpaceId, DateTime startDateTime, DateTime endDateTime, int expectedAttendees)
    {
        EventEntityId = eventEntityId;
        EventNumber = eventNumber;
        EventName = eventName;
        EventSpaceId = eventSpaceId;
        StartDateTime = startDateTime;
        EndDateTime = endDateTime;
        ExpectedAttendees = expectedAttendees;
    }

    public Guid EventEntityId { get; private set; }
    public string EventNumber { get; private set; }
    public string EventName { get; private set; }
    public Guid EventSpaceId { get; private set; }
    public DateTime StartDateTime { get; private set; }
    public DateTime EndDateTime { get; private set; }
    public int ExpectedAttendees { get; private set; }
}

/// <summary>
/// Domain event fired when an event is confirmed
/// </summary>
public class EventConfirmedEvent : DomainEvent
{
    public EventConfirmedEvent(Guid eventEntityId, string eventNumber, string eventName, DateTime startDateTime, DateTime endDateTime)
    {
        EventEntityId = eventEntityId;
        EventNumber = eventNumber;
        EventName = eventName;
        StartDateTime = startDateTime;
        EndDateTime = endDateTime;
    }

    public Guid EventEntityId { get; private set; }
    public string EventNumber { get; private set; }
    public string EventName { get; private set; }
    public DateTime StartDateTime { get; private set; }
    public DateTime EndDateTime { get; private set; }
}

/// <summary>
/// Domain event fired when an event is started
/// </summary>
public class EventStartedEvent : DomainEvent
{
    public EventStartedEvent(Guid eventEntityId, string eventNumber, string eventName, DateTime actualStartTime)
    {
        EventEntityId = eventEntityId;
        EventNumber = eventNumber;
        EventName = eventName;
        ActualStartTime = actualStartTime;
    }

    public Guid EventEntityId { get; private set; }
    public string EventNumber { get; private set; }
    public string EventName { get; private set; }
    public DateTime ActualStartTime { get; private set; }
}

/// <summary>
/// Domain event fired when an event is completed
/// </summary>
public class EventCompletedEvent : DomainEvent
{
    public EventCompletedEvent(Guid eventEntityId, string eventNumber, string eventName, int expectedAttendees, int actualAttendees)
    {
        EventEntityId = eventEntityId;
        EventNumber = eventNumber;
        EventName = eventName;
        ExpectedAttendees = expectedAttendees;
        ActualAttendees = actualAttendees;
    }

    public Guid EventEntityId { get; private set; }
    public string EventNumber { get; private set; }
    public string EventName { get; private set; }
    public int ExpectedAttendees { get; private set; }
    public int ActualAttendees { get; private set; }
}

/// <summary>
/// Domain event fired when an event is cancelled
/// </summary>
public class EventCancelledEvent : DomainEvent
{
    public EventCancelledEvent(Guid eventEntityId, string eventNumber, string eventName, string reason, Guid cancelledByUserId)
    {
        EventEntityId = eventEntityId;
        EventNumber = eventNumber;
        EventName = eventName;
        Reason = reason;
        CancelledByUserId = cancelledByUserId;
    }

    public Guid EventEntityId { get; private set; }
    public string EventNumber { get; private set; }
    public string EventName { get; private set; }
    public string Reason { get; private set; }
    public Guid CancelledByUserId { get; private set; }
}

/// <summary>
/// Domain event fired when a payment is received for an event
/// </summary>
public class EventPaymentReceivedEvent : DomainEvent
{
    public EventPaymentReceivedEvent(Guid eventEntityId, decimal amount, string paymentMethod, string reference)
    {
        EventEntityId = eventEntityId;
        Amount = amount;
        PaymentMethod = paymentMethod;
        Reference = reference;
    }

    public Guid EventEntityId { get; private set; }
    public decimal Amount { get; private set; }
    public string PaymentMethod { get; private set; }
    public string Reference { get; private set; }
}

/// <summary>
/// Domain event fired when an event space is made unavailable
/// </summary>
public class EventSpaceUnavailabilityAddedEvent : DomainEvent
{
    public EventSpaceUnavailabilityAddedEvent(Guid eventSpaceId, string eventSpaceName, DateTime startDateTime, DateTime endDateTime, string reason)
    {
        EventSpaceId = eventSpaceId;
        EventSpaceName = eventSpaceName;
        StartDateTime = startDateTime;
        EndDateTime = endDateTime;
        Reason = reason;
    }

    public Guid EventSpaceId { get; private set; }
    public string EventSpaceName { get; private set; }
    public DateTime StartDateTime { get; private set; }
    public DateTime EndDateTime { get; private set; }
    public string Reason { get; private set; }
}

/// <summary>
/// Domain event fired when an event space is deactivated
/// </summary>
public class EventSpaceDeactivatedEvent : DomainEvent
{
    public EventSpaceDeactivatedEvent(Guid eventSpaceId, string eventSpaceName, string reason)
    {
        EventSpaceId = eventSpaceId;
        EventSpaceName = eventSpaceName;
        Reason = reason;
    }

    public Guid EventSpaceId { get; private set; }
    public string EventSpaceName { get; private set; }
    public string Reason { get; private set; }
}

/// <summary>
/// Domain event fired when an event space is activated
/// </summary>
public class EventSpaceActivatedEvent : DomainEvent
{
    public EventSpaceActivatedEvent(Guid eventSpaceId, string eventSpaceName)
    {
        EventSpaceId = eventSpaceId;
        EventSpaceName = eventSpaceName;
    }

    public Guid EventSpaceId { get; private set; }
    public string EventSpaceName { get; private set; }
}

/// <summary>
/// Domain event fired when an attendee checks in to an event
/// </summary>
public class AttendeeCheckedInEvent : DomainEvent
{
    public AttendeeCheckedInEvent(Guid eventEntityId, Guid attendeeId, string attendeeName, DateTime checkInTime)
    {
        EventEntityId = eventEntityId;
        AttendeeId = attendeeId;
        AttendeeName = attendeeName;
        CheckInTime = checkInTime;
    }

    public Guid EventEntityId { get; private set; }
    public Guid AttendeeId { get; private set; }
    public string AttendeeName { get; private set; }
    public DateTime CheckInTime { get; private set; }
}