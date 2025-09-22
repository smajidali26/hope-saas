using Hope.Core.Entities.Events;
using Hope.Core.Entities;
using Hope.Application.DTOs.Requests;
using Hope.Application.DTOs.Responses;

namespace Hope.Application.Common.Interfaces.Events;

/// <summary>
/// Application service interface for EventService management
/// </summary>
public interface IEventServiceService
{
    Task<EventService?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<EventService>> GetByEventAsync(Guid eventId, CancellationToken cancellationToken = default);
    Task<IEnumerable<EventService>> GetByCategoryAsync(Guid eventId, EventServiceCategory category, CancellationToken cancellationToken = default);
    Task<EventService> CreateAsync(EventService eventService, CancellationToken cancellationToken = default);
    Task<EventService> UpdateAsync(EventService eventService, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<EventService> ConfirmServiceAsync(Guid serviceId, Guid confirmedByUserId, CancellationToken cancellationToken = default);
    Task<EventService> CancelServiceAsync(Guid serviceId, string reason, CancellationToken cancellationToken = default);
    Task<EventService> StartServiceAsync(Guid serviceId, CancellationToken cancellationToken = default);
    Task<EventService> CompleteServiceAsync(Guid serviceId, CancellationToken cancellationToken = default);
    Task<decimal> CalculateServicesCostAsync(Guid eventId, CancellationToken cancellationToken = default);
    Task<IEnumerable<EventService>> GetConflictingServicesAsync(Guid eventId, DateTime startTime, DateTime endTime, CancellationToken cancellationToken = default);
    Task<SetupTeardownTimeRequirementsDto> CalculateSetupTeardownTimesAsync(Guid eventId, CancellationToken cancellationToken = default);
}