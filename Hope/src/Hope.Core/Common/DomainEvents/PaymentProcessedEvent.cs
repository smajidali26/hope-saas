using Hope.Core.Entities;

namespace Hope.Core.Common.DomainEvents;

/// <summary>
/// Domain event triggered when a payment is processed
/// </summary>
public class PaymentProcessedEvent : DomainEvent
{
    public Guid PaymentId { get; private set; }
    public Guid ReservationId { get; private set; }
    public decimal Amount { get; private set; }
    public PaymentMethod Method { get; private set; }
    public PaymentStatus Status { get; private set; }

    public PaymentProcessedEvent(Guid paymentId, Guid reservationId, decimal amount, 
        PaymentMethod method, PaymentStatus status)
    {
        PaymentId = paymentId;
        ReservationId = reservationId;
        Amount = amount;
        Method = method;
        Status = status;
    }
}