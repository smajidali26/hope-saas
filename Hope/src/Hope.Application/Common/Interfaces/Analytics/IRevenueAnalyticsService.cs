using Hope.Core.Entities.Analytics;

namespace Hope.Application.Common.Interfaces.Analytics;

/// <summary>
/// Revenue analytics service interface for revenue tracking and metrics
/// </summary>
public interface IRevenueAnalyticsService
{
    Task<RevenueAnalytics?> GetByHotelAndDateAsync(Guid hotelId, DateTime date, CancellationToken cancellationToken = default);
    Task<IEnumerable<RevenueAnalytics>> GetByHotelAsync(Guid hotelId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);
    Task<RevenueAnalytics> GenerateAnalyticsAsync(Guid hotelId, DateTime date, CancellationToken cancellationToken = default);
    Task<decimal> GetTotalRevenueAsync(Guid hotelId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);
    Task<IEnumerable<(DateTime Date, decimal Revenue)>> GetRevenueTrendAsync(Guid hotelId, int days, CancellationToken cancellationToken = default);
}