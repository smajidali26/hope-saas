using Hope.Core.Entities.Analytics;

namespace Hope.Application.Common.Interfaces.Analytics;

/// <summary>
/// Guest analytics service interface for AI-driven guest behavior analysis
/// </summary>
public interface IGuestAnalyticsService
{
    Task<GuestAnalytics?> GetByGuestIdAsync(Guid guestId, CancellationToken cancellationToken = default);
    Task<IEnumerable<GuestAnalytics>> GetTopSpendersAsync(int count = 10, CancellationToken cancellationToken = default);
    Task<GuestAnalytics> UpdateAnalyticsAsync(Guid guestId, CancellationToken cancellationToken = default);
    Task<decimal> CalculateGuestLifetimeValueAsync(Guid guestId, CancellationToken cancellationToken = default);
    Task<string> DetermineGuestSegmentAsync(Guid guestId, CancellationToken cancellationToken = default);
}