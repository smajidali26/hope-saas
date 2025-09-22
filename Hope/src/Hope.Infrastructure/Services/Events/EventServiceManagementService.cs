using Hope.Application.Common.Interfaces.Events;
using Hope.Application.Common.Interfaces.Domain;
using Hope.Application.DTOs.Requests;
using Hope.Application.DTOs.Responses;
using Hope.Core.Entities.Events;
using Hope.Core.Entities;
using Hope.Infrastructure.Data;
using Hope.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

// Use alias to avoid naming conflicts
using EventServiceEntity = Hope.Core.Entities.Events.EventService;

namespace Hope.Infrastructure.Services.Events;

/// <summary>
/// Implementation of EventService management service (for event services, not events themselves)
/// </summary>
public class EventServiceManagementService : BaseService<EventServiceEntity>, IEventServiceService
{
    private readonly ILogger<EventServiceManagementService> _logger;
    private readonly IEventManagementService _eventManagementService;

    public EventServiceManagementService(
        HopeDbContext context,
        ILogger<EventServiceManagementService> logger,
        IEventManagementService eventManagementService) 
        : base(context)
    {
        _logger = logger;
        _eventManagementService = eventManagementService;
    }

    public async Task<IEnumerable<EventServiceEntity>> GetByEventAsync(Guid eventId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(es => es.EventId == eventId)
            .OrderBy(es => es.ServiceDate)
            .ThenBy(es => es.ServiceStartTime)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<EventServiceEntity>> GetByCategoryAsync(Guid eventId, EventServiceCategory category, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(es => es.EventId == eventId && es.Category == category)
            .OrderBy(es => es.ServiceDate)
            .ThenBy(es => es.ServiceStartTime)
            .ToListAsync(cancellationToken);
    }

    public async Task<EventServiceEntity> ConfirmServiceAsync(Guid serviceId, Guid confirmedByUserId, CancellationToken cancellationToken = default)
    {
        var service = await GetByIdAsync(serviceId, cancellationToken);
        if (service == null)
            throw new InvalidOperationException($"Event service with ID {serviceId} not found");

        service.Confirm(confirmedByUserId);
        return await UpdateAsync(service, cancellationToken);
    }

    public async Task<EventServiceEntity> CancelServiceAsync(Guid serviceId, string reason, CancellationToken cancellationToken = default)
    {
        var service = await GetByIdAsync(serviceId, cancellationToken);
        if (service == null)
            throw new InvalidOperationException($"Event service with ID {serviceId} not found");

        service.Cancel(reason);
        return await UpdateAsync(service, cancellationToken);
    }

    public async Task<EventServiceEntity> StartServiceAsync(Guid serviceId, CancellationToken cancellationToken = default)
    {
        var service = await GetByIdAsync(serviceId, cancellationToken);
        if (service == null)
            throw new InvalidOperationException($"Event service with ID {serviceId} not found");

        service.StartService();
        return await UpdateAsync(service, cancellationToken);
    }

    public async Task<EventServiceEntity> CompleteServiceAsync(Guid serviceId, CancellationToken cancellationToken = default)
    {
        var service = await GetByIdAsync(serviceId, cancellationToken);
        if (service == null)
            throw new InvalidOperationException($"Event service with ID {serviceId} not found");

        service.MarkAsCompleted();
        return await UpdateAsync(service, cancellationToken);
    }

    public async Task<decimal> CalculateServicesCostAsync(Guid eventId, CancellationToken cancellationToken = default)
    {
        var services = await GetByEventAsync(eventId, cancellationToken);
        return services.Sum(s => s.TotalPrice);
    }

    public async Task<IEnumerable<EventServiceEntity>> GetConflictingServicesAsync(Guid eventId, DateTime startTime, DateTime endTime, CancellationToken cancellationToken = default)
    {
        var services = await GetByEventAsync(eventId, cancellationToken);
        var targetService = new EventServiceEntity
        {
            ServiceDate = startTime.Date,
            ServiceStartTime = startTime.TimeOfDay,
            ServiceEndTime = endTime.TimeOfDay
        };

        return services.Where(s => s.ConflictsWith(targetService));
    }

    public async Task<SetupTeardownTimeRequirementsDto> CalculateSetupTeardownTimesAsync(Guid eventId, CancellationToken cancellationToken = default)
    {
        var eventEntity = await _context.Events
            .Include(e => e.EventServices)
            .FirstOrDefaultAsync(e => e.Id == eventId, cancellationToken);

        if (eventEntity == null)
            throw new InvalidOperationException($"Event with ID {eventId} not found");

        var result = _eventManagementService.CalculateSetupTeardownTimes(eventEntity, eventEntity.EventServices);

        return new SetupTeardownTimeRequirementsDto
        {
            RecommendedSetupTime = result.SetupTime,
            RecommendedTeardownTime = result.TeardownTime,
            SetupTasks = result.SetupTasks,
            TeardownTasks = result.TeardownTasks,
            RequiredStaffCount = result.StaffCount
        };
    }

    // Explicit interface implementations to match the expected return types
    async Task<EventServiceEntity?> IEventServiceService.GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await GetByIdAsync(id, cancellationToken);
    }

    async Task<EventServiceEntity> IEventServiceService.CreateAsync(EventServiceEntity eventService, CancellationToken cancellationToken)
    {
        return await CreateAsync(eventService, cancellationToken);
    }

    async Task<EventServiceEntity> IEventServiceService.UpdateAsync(EventServiceEntity eventService, CancellationToken cancellationToken)
    {
        return await UpdateAsync(eventService, cancellationToken);
    }
}