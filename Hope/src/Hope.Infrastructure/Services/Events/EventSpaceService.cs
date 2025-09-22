using Hope.Application.Common.Interfaces;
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

namespace Hope.Infrastructure.Services.Events;

/// <summary>
/// Implementation of EventSpace service
/// </summary>
public class EventSpaceService : BaseTenantAggregateService<EventSpace>, IEventSpaceService
{
    private readonly ILogger<EventSpaceService> _logger;
    private readonly IEventManagementService _eventManagementService;

    public EventSpaceService(
        HopeDbContext context, 
        ITenantContext tenantContext,
        ILogger<EventSpaceService> logger,
        IEventManagementService eventManagementService) 
        : base(context, tenantContext)
    {
        _logger = logger;
        _eventManagementService = eventManagementService;
    }

    public async Task<IEnumerable<EventSpace>> GetByHotelAsync(Guid hotelId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(es => es.Equipment)
            .Where(es => es.HotelId == hotelId)
            .OrderBy(es => es.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<EventSpace>> GetAvailableSpacesAsync(Guid hotelId, DateTime startDateTime, DateTime endDateTime, int? minCapacity = null, CancellationToken cancellationToken = default)
    {
        var query = _dbSet
            .Include(es => es.Events)
            .Include(es => es.UnavailablePeriods)
            .Where(es => es.HotelId == hotelId && es.IsActive);

        if (minCapacity.HasValue)
        {
            query = query.Where(es => es.MaxCapacity >= minCapacity.Value);
        }

        var spaces = await query.ToListAsync(cancellationToken);

        return spaces.Where(es => es.IsAvailable(startDateTime, endDateTime));
    }

    public async Task<IEnumerable<EventSpace>> GetByTypeAsync(Guid hotelId, EventSpaceType type, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(es => es.HotelId == hotelId && es.Type == type && es.IsActive)
            .OrderBy(es => es.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> IsAvailableAsync(Guid eventSpaceId, DateTime startDateTime, DateTime endDateTime, Guid? excludeEventId = null, CancellationToken cancellationToken = default)
    {
        var eventSpace = await _dbSet
            .Include(es => es.Events)
            .Include(es => es.UnavailablePeriods)
            .FirstOrDefaultAsync(es => es.Id == eventSpaceId, cancellationToken);

        return eventSpace?.IsAvailable(startDateTime, endDateTime, excludeEventId) ?? false;
    }

    public async Task<decimal> CalculateRentalCostAsync(Guid eventSpaceId, DateTime startDateTime, DateTime endDateTime, bool includeCleaningFee = true, CancellationToken cancellationToken = default)
    {
        var eventSpace = await GetByIdAsync(eventSpaceId, cancellationToken);
        return eventSpace?.CalculateRentalCost(startDateTime, endDateTime, includeCleaningFee) ?? 0;
    }

    public async Task<EventSpace> AddUnavailablePeriodAsync(Guid eventSpaceId, DateTime startDateTime, DateTime endDateTime, string reason, Hope.Core.Entities.Events.UnavailabilityType type, CancellationToken cancellationToken = default)
    {
        var eventSpace = await GetByIdAsync(eventSpaceId, cancellationToken);
        if (eventSpace == null)
            throw new InvalidOperationException($"Event space with ID {eventSpaceId} not found");

        eventSpace.AddUnavailablePeriod(startDateTime, endDateTime, reason, type);
        return await UpdateAsync(eventSpace, cancellationToken);
    }

    public async Task<EventSpace> DeactivateAsync(Guid eventSpaceId, string reason, CancellationToken cancellationToken = default)
    {
        var eventSpace = await GetByIdAsync(eventSpaceId, cancellationToken);
        if (eventSpace == null)
            throw new InvalidOperationException($"Event space with ID {eventSpaceId} not found");

        eventSpace.Deactivate(reason);
        return await UpdateAsync(eventSpace, cancellationToken);
    }

    public async Task<EventSpace> ActivateAsync(Guid eventSpaceId, CancellationToken cancellationToken = default)
    {
        var eventSpace = await GetByIdAsync(eventSpaceId, cancellationToken);
        if (eventSpace == null)
            throw new InvalidOperationException($"Event space with ID {eventSpaceId} not found");

        eventSpace.Activate();
        return await UpdateAsync(eventSpace, cancellationToken);
    }

    public async Task<EventSpaceLayoutRecommendationDto> RecommendLayoutAsync(EventSpaceLayoutRequestDto request, CancellationToken cancellationToken = default)
    {
        var eventSpace = await GetByIdAsync(request.EventSpaceId, cancellationToken);
        if (eventSpace == null)
            throw new InvalidOperationException($"Event space with ID {request.EventSpaceId} not found");

        var result = _eventManagementService.RecommendLayout(eventSpace, request.AttendeeCount, request.EventType);

        return new EventSpaceLayoutRecommendationDto
        {
            LayoutType = result.LayoutType,
            RecommendedCapacity = result.RecommendedCapacity,
            LayoutConfiguration = result.Configuration,
            RequiredEquipment = result.Equipment,
            AdditionalCost = result.Cost
        };
    }
}