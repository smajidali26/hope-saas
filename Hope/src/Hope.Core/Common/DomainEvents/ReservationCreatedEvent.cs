namespace Hope.Core.Common.DomainEvents;

/// <summary>
/// Domain event triggered when a new reservation is created
/// </summary>
public class ReservationCreatedEvent : DomainEvent
{
    public Guid ReservationId { get; private set; }
    public Guid GuestId { get; private set; }
    public Guid RoomId { get; private set; }
    public DateTime CheckInDate { get; private set; }
    public DateTime CheckOutDate { get; private set; }

    public ReservationCreatedEvent(Guid reservationId, Guid guestId, Guid roomId, 
        DateTime checkInDate, DateTime checkOutDate)
    {
        ReservationId = reservationId;
        GuestId = guestId;
        RoomId = roomId;
        CheckInDate = checkInDate;
        CheckOutDate = checkOutDate;
    }
}