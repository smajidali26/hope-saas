using Hope.Core.Entities;

namespace Hope.Application.Common.Interfaces.Core;

/// <summary>
/// Payment service interface for financial transaction management
/// </summary>
public interface IPaymentService
{
    Task<Payment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Payment>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Payment> CreateAsync(Payment payment, CancellationToken cancellationToken = default);
    Task<Payment> UpdateAsync(Payment payment, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    
    // Payment-specific operations
    Task<IEnumerable<Payment>> GetByReservationIdAsync(Guid reservationId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Payment>> GetByGuestIdAsync(Guid guestId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Payment>> GetByStatusAsync(PaymentStatus status, CancellationToken cancellationToken = default);
    Task<IEnumerable<Payment>> GetByMethodAsync(PaymentMethod method, CancellationToken cancellationToken = default);
    Task<IEnumerable<Payment>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
    Task<Payment> ProcessPaymentAsync(Guid reservationId, decimal amount, PaymentMethod method, string? reference = null, CancellationToken cancellationToken = default);
    Task<Payment> RefundPaymentAsync(Guid paymentId, decimal amount, string reason, CancellationToken cancellationToken = default);
    Task<decimal> GetTotalPaymentsAsync(Guid reservationId, CancellationToken cancellationToken = default);
    Task<decimal> GetRevenueByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
}