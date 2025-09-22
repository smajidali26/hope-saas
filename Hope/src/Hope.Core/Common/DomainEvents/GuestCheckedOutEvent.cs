namespace Hope.Core.Common.DomainEvents;

/// <summary>
/// Domain event triggered when a guest checks out
/// </summary>
public class GuestCheckedOutEvent : DomainEvent
{
    public Guid ReservationId { get; private set; }
    public Guid GuestId { get; private set; }
    public DateTime CheckOutTime { get; private set; }
    public decimal TotalAmount { get; private set; }

    public GuestCheckedOutEvent(Guid reservationId, Guid guestId, DateTime checkOutTime, decimal totalAmount)
    {
        ReservationId = reservationId;
        GuestId = guestId;
        CheckOutTime = checkOutTime;
        TotalAmount = totalAmount;
    }
}