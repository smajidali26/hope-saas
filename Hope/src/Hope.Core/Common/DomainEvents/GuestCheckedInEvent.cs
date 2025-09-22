namespace Hope.Core.Common.DomainEvents;

/// <summary>
/// Domain event triggered when a guest checks in
/// </summary>
public class GuestCheckedInEvent : DomainEvent
{
    public Guid ReservationId { get; private set; }
    public Guid GuestId { get; private set; }
    public DateTime CheckInTime { get; private set; }

    public GuestCheckedInEvent(Guid reservationId, Guid guestId, DateTime checkInTime)
    {
        ReservationId = reservationId;
        GuestId = guestId;
        CheckInTime = checkInTime;
    }
}