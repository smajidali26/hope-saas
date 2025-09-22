using Hope.Application.Common.Interfaces.Core;
using Hope.Core.Entities;
using Hope.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hope.Infrastructure.Services.Core;

/// <summary>
/// Payment service implementation for financial transaction management
/// </summary>
public class PaymentService : BaseService<Payment>, IPaymentService
{
    private readonly ILogger<PaymentService> _logger;

    public PaymentService(HopeDbContext context, ILogger<PaymentService> logger) : base(context)
    {
        _logger = logger;
    }

    public override async Task<Payment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Payments
            .Include(p => p.Reservation)
                .ThenInclude(r => r.Guest)
            .Include(p => p.Reservation)
                .ThenInclude(r => r.Room)
                .ThenInclude(r => r.Hotel)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Payment>> GetByReservationIdAsync(Guid reservationId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(reservationId.ToString(), nameof(reservationId));

        return await _context.Payments
            .Where(p => p.ReservationId == reservationId)
            .OrderByDescending(p => p.PaymentDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Payment>> GetByGuestIdAsync(Guid guestId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(guestId.ToString(), nameof(guestId));

        return await _context.Payments
            .Include(p => p.Reservation)
                .ThenInclude(r => r.Room)
                .ThenInclude(r => r.Hotel)
            .Where(p => p.Reservation.GuestId == guestId)
            .OrderByDescending(p => p.PaymentDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Payment>> GetByStatusAsync(PaymentStatus status, CancellationToken cancellationToken = default)
    {
        return await _context.Payments
            .Include(p => p.Reservation)
                .ThenInclude(r => r.Guest)
            .Where(p => p.Status == status)
            .OrderByDescending(p => p.PaymentDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Payment>> GetByMethodAsync(PaymentMethod method, CancellationToken cancellationToken = default)
    {
        return await _context.Payments
            .Include(p => p.Reservation)
                .ThenInclude(r => r.Guest)
            .Where(p => p.Method == method)
            .OrderByDescending(p => p.PaymentDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Payment>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
    {
        if (startDate > endDate)
            throw new ArgumentException("Start date must be before end date");

        return await _context.Payments
            .Include(p => p.Reservation)
                .ThenInclude(r => r.Guest)
            .Where(p => p.PaymentDate >= startDate && p.PaymentDate <= endDate)
            .OrderBy(p => p.PaymentDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<Payment> ProcessPaymentAsync(Guid reservationId, decimal amount, PaymentMethod method, string? reference = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(reservationId.ToString(), nameof(reservationId));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount, nameof(amount));

        // Verify reservation exists
        var reservation = await _context.Reservations.FindAsync(new object[] { reservationId }, cancellationToken);
        if (reservation == null)
            throw new InvalidOperationException($"Reservation {reservationId} not found");

        var payment = new Payment
        {
            ReservationId = reservationId,
            Amount = amount,
            Method = method,
            Status = PaymentStatus.Completed, // In real implementation, this would be pending until processed
            PaymentDate = DateTime.UtcNow,
            TransactionId = reference ?? Guid.NewGuid().ToString("N")[..8].ToUpperInvariant(),
            Notes = $"Payment processed via {method}"
        };

        var result = await CreateAsync(payment, cancellationToken);

        // Update reservation paid amount
        var totalPaid = await GetTotalPaymentsAsync(reservationId, cancellationToken);
        reservation.PaidAmount = totalPaid;
        _context.Reservations.Update(reservation);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Processed payment {PaymentId} for reservation {ReservationId}, amount: {Amount}", 
            payment.Id, reservationId, amount);

        return result;
    }

    public async Task<Payment> RefundPaymentAsync(Guid paymentId, decimal amount, string reason, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(paymentId.ToString(), nameof(paymentId));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount, nameof(amount));
        ArgumentException.ThrowIfNullOrWhiteSpace(reason, nameof(reason));

        var originalPayment = await GetByIdAsync(paymentId, cancellationToken);
        if (originalPayment == null)
            throw new InvalidOperationException($"Payment {paymentId} not found");

        if (originalPayment.Status != PaymentStatus.Completed)
            throw new InvalidOperationException($"Payment {paymentId} cannot be refunded - status is {originalPayment.Status}");

        if (amount > originalPayment.Amount)
            throw new InvalidOperationException($"Refund amount cannot exceed original payment amount");

        var refundPayment = new Payment
        {
            ReservationId = originalPayment.ReservationId,
            Amount = -amount, // Negative amount for refund
            Method = originalPayment.Method,
            Status = PaymentStatus.Refunded,
            PaymentDate = DateTime.UtcNow,
            TransactionId = $"REF-{originalPayment.TransactionId}",
            Notes = $"Refund for payment {originalPayment.TransactionId}. Reason: {reason}"
        };

        var result = await CreateAsync(refundPayment, cancellationToken);

        // Update original payment status if fully refunded
        if (amount == originalPayment.Amount)
        {
            originalPayment.Status = PaymentStatus.Refunded;
            await UpdateAsync(originalPayment, cancellationToken);
        }

        // Update reservation paid amount
        var totalPaid = await GetTotalPaymentsAsync(originalPayment.ReservationId, cancellationToken);
        var reservation = await _context.Reservations.FindAsync(new object[] { originalPayment.ReservationId }, cancellationToken);
        if (reservation != null)
        {
            reservation.PaidAmount = totalPaid;
            _context.Reservations.Update(reservation);
            await _context.SaveChangesAsync(cancellationToken);
        }

        _logger.LogInformation("Processed refund {PaymentId} for original payment {OriginalPaymentId}, amount: {Amount}", 
            result.Id, paymentId, amount);

        return result;
    }

    public async Task<decimal> GetTotalPaymentsAsync(Guid reservationId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(reservationId.ToString(), nameof(reservationId));

        return await _context.Payments
            .Where(p => p.ReservationId == reservationId && 
                       (p.Status == PaymentStatus.Completed || p.Status == PaymentStatus.Refunded))
            .SumAsync(p => p.Amount, cancellationToken);
    }

    public async Task<decimal> GetRevenueByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
    {
        if (startDate > endDate)
            throw new ArgumentException("Start date must be before end date");

        return await _context.Payments
            .Where(p => p.PaymentDate >= startDate && 
                       p.PaymentDate <= endDate && 
                       p.Status == PaymentStatus.Completed &&
                       p.Amount > 0) // Exclude refunds
            .SumAsync(p => p.Amount, cancellationToken);
    }

    public override async Task<Payment> CreateAsync(Payment payment, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(payment);

        // Validate reservation exists
        var reservationExists = await _context.Reservations.AnyAsync(r => r.Id == payment.ReservationId, cancellationToken);
        if (!reservationExists)
            throw new InvalidOperationException($"Reservation {payment.ReservationId} not found");

        var result = await base.CreateAsync(payment, cancellationToken);

        _logger.LogInformation("Created payment {PaymentId} for reservation {ReservationId}", 
            payment.Id, payment.ReservationId);

        return result;
    }
}