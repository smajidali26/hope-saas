using Hope.Core.Entities.Events;
using Hope.Core.Entities;
using Hope.Application.DTOs.Requests;
using Hope.Application.DTOs.Responses;

namespace Hope.Application.Common.Interfaces.Events;

/// <summary>
/// Application service interface for EventSpace management
/// </summary>
public interface IEventSpaceService
{
    Task<EventSpace?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<EventSpace>> GetByHotelAsync(Guid hotelId, CancellationToken cancellationToken = default);
    Task<IEnumerable<EventSpace>> GetAvailableSpacesAsync(Guid hotelId, DateTime startDateTime, DateTime endDateTime, int? minCapacity = null, CancellationToken cancellationToken = default);
    Task<IEnumerable<EventSpace>> GetByTypeAsync(Guid hotelId, EventSpaceType type, CancellationToken cancellationToken = default);
    Task<EventSpace> CreateAsync(EventSpace eventSpace, CancellationToken cancellationToken = default);
    Task<EventSpace> UpdateAsync(EventSpace eventSpace, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> IsAvailableAsync(Guid eventSpaceId, DateTime startDateTime, DateTime endDateTime, Guid? excludeEventId = null, CancellationToken cancellationToken = default);
    Task<decimal> CalculateRentalCostAsync(Guid eventSpaceId, DateTime startDateTime, DateTime endDateTime, bool includeCleaningFee = true, CancellationToken cancellationToken = default);
    Task<EventSpace> AddUnavailablePeriodAsync(Guid eventSpaceId, DateTime startDateTime, DateTime endDateTime, string reason, Hope.Core.Entities.Events.UnavailabilityType type, CancellationToken cancellationToken = default);
    Task<EventSpace> DeactivateAsync(Guid eventSpaceId, string reason, CancellationToken cancellationToken = default);
    Task<EventSpace> ActivateAsync(Guid eventSpaceId, CancellationToken cancellationToken = default);
    Task<EventSpaceLayoutRecommendationDto> RecommendLayoutAsync(EventSpaceLayoutRequestDto request, CancellationToken cancellationToken = default);
}