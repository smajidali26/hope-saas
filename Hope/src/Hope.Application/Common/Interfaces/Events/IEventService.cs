using Hope.Core.Entities.Events;
using Hope.Core.Entities;
using Hope.Application.DTOs.Requests;
using Hope.Application.DTOs.Responses;

namespace Hope.Application.Common.Interfaces.Events;

/// <summary>
/// Application service interface for Event management
/// </summary>
public interface IEventService
{
    Task<Event?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Event?> GetByEventNumberAsync(string eventNumber, CancellationToken cancellationToken = default);
    Task<IEnumerable<Event>> GetByHotelAsync(Guid hotelId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Event>> GetByDateRangeAsync(Guid hotelId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
    Task<IEnumerable<Event>> GetByStatusAsync(Guid hotelId, EventStatus status, CancellationToken cancellationToken = default);
    Task<IEnumerable<Event>> GetUpcomingEventsAsync(Guid hotelId, int days = 30, CancellationToken cancellationToken = default);
    Task<Event> CreateAsync(Event eventEntity, CancellationToken cancellationToken = default);
    Task<Event> UpdateAsync(Event eventEntity, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Event> ConfirmEventAsync(Guid eventId, CancellationToken cancellationToken = default);
    Task<Event> StartEventAsync(Guid eventId, CancellationToken cancellationToken = default);
    Task<Event> CompleteEventAsync(Guid eventId, int actualAttendees, CancellationToken cancellationToken = default);
    Task<Event> CancelEventAsync(Guid eventId, string reason, Guid cancelledByUserId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Event>> SearchEventsAsync(string searchTerm, Guid? hotelId = null, CancellationToken cancellationToken = default);
    Task<EventSchedulingResultDto> ValidateEventSchedulingAsync(EventSchedulingValidationRequestDto request, CancellationToken cancellationToken = default);
    Task<decimal> CalculateEventCostAsync(Guid eventId, CancellationToken cancellationToken = default);
}