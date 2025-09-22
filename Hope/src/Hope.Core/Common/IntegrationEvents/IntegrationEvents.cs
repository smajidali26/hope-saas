using Hope.Core.Common;

namespace Hope.Core.Common.IntegrationEvents;

/// <summary>
/// Base class for integration events that cross bounded contexts
/// </summary>
public abstract class IntegrationEvent : IDomainEvent
{
    protected IntegrationEvent()
    {
        EventId = Guid.NewGuid();
        OccurredOn = DateTime.UtcNow;
    }

    public Guid EventId { get; private set; }
    public DateTime OccurredOn { get; private set; }
    public bool IsIntegrationEvent => true;
}

/// <summary>
/// Integration event fired when a new organization is created
/// </summary>
public class OrganizationCreatedIntegrationEvent : IntegrationEvent
{
    public OrganizationCreatedIntegrationEvent(Guid organizationId, string organizationName, string contactEmail)
    {
        OrganizationId = organizationId;
        OrganizationName = organizationName;
        ContactEmail = contactEmail;
    }

    public Guid OrganizationId { get; private set; }
    public string OrganizationName { get; private set; }
    public string ContactEmail { get; private set; }
}

/// <summary>
/// Integration event fired when a user is created
/// </summary>
public class UserCreatedIntegrationEvent : IntegrationEvent
{
    public UserCreatedIntegrationEvent(Guid userId, Guid organizationId, string email, string firstName, string lastName)
    {
        UserId = userId;
        OrganizationId = organizationId;
        Email = email;
        FirstName = firstName;
        LastName = lastName;
    }

    public Guid UserId { get; private set; }
    public Guid OrganizationId { get; private set; }
    public string Email { get; private set; }
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
}

/// <summary>
/// Integration event fired when a subscription is created or changed
/// </summary>
public class SubscriptionChangedIntegrationEvent : IntegrationEvent
{
    public SubscriptionChangedIntegrationEvent(Guid subscriptionId, Guid organizationId, string planName, string status, decimal amount)
    {
        SubscriptionId = subscriptionId;
        OrganizationId = organizationId;
        PlanName = planName;
        Status = status;
        Amount = amount;
    }

    public Guid SubscriptionId { get; private set; }
    public Guid OrganizationId { get; private set; }
    public string PlanName { get; private set; }
    public string Status { get; private set; }
    public decimal Amount { get; private set; }
}

/// <summary>
/// Integration event fired when a hotel is created
/// </summary>
public class HotelCreatedIntegrationEvent : IntegrationEvent
{
    public HotelCreatedIntegrationEvent(Guid hotelId, Guid organizationId, string hotelName, string city, string country)
    {
        HotelId = hotelId;
        OrganizationId = organizationId;
        HotelName = hotelName;
        City = city;
        Country = country;
    }

    public Guid HotelId { get; private set; }
    public Guid OrganizationId { get; private set; }
    public string HotelName { get; private set; }
    public string City { get; private set; }
    public string Country { get; private set; }
}

/// <summary>
/// Integration event fired when a reservation is confirmed
/// </summary>
public class ReservationConfirmedIntegrationEvent : IntegrationEvent
{
    public ReservationConfirmedIntegrationEvent(Guid reservationId, Guid hotelId, Guid guestId, DateTime checkIn, DateTime checkOut, decimal totalAmount)
    {
        ReservationId = reservationId;
        HotelId = hotelId;
        GuestId = guestId;
        CheckIn = checkIn;
        CheckOut = checkOut;
        TotalAmount = totalAmount;
    }

    public Guid ReservationId { get; private set; }
    public Guid HotelId { get; private set; }
    public Guid GuestId { get; private set; }
    public DateTime CheckIn { get; private set; }
    public DateTime CheckOut { get; private set; }
    public decimal TotalAmount { get; private set; }
}