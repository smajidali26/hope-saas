using Hope.Core.Entities.Events;
using Hope.Core.Entities;
using Hope.Application.DTOs.Requests;
using Hope.Application.DTOs.Responses;

namespace Hope.Application.Common.Interfaces.Events;

/// <summary>
/// Application service interface for Event Analytics and Reporting
/// </summary>
public interface IEventAnalyticsService
{
    Task<EventMetrics> GetEventMetricsAsync(Guid hotelId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
    Task<IEnumerable<EventRevenueAnalytics>> GetRevenueAnalyticsAsync(Guid hotelId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
    Task<EventSpaceUtilization> GetSpaceUtilizationAsync(Guid eventSpaceId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
    Task<IEnumerable<AttendanceAnalytics>> GetAttendanceAnalyticsAsync(Guid hotelId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
    Task<CustomerSatisfactionMetrics> GetCustomerSatisfactionAsync(Guid hotelId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
    Task<IEnumerable<EventTrend>> GetEventTrendsAsync(Guid hotelId, int months = 12, CancellationToken cancellationToken = default);
    Task<PopularityAnalytics> GetPopularEventTypesAsync(Guid hotelId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
    Task<CateringRequirementsDto> CalculateCateringRequirementsAsync(CateringRequirementsRequestDto request, CancellationToken cancellationToken = default);
}