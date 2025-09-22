using Hope.Application.Common.Interfaces;
using Hope.Application.Common.Interfaces.Events;
using Hope.Application.Common.Interfaces.Domain;
using Hope.Application.DTOs.Requests;
using Hope.Application.DTOs.Responses;
using Hope.Core.Common.DomainEvents;
using Hope.Core.Entities.Events;
using Hope.Core.Entities;
using Hope.Infrastructure.Data;
using Hope.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hope.Infrastructure.Services.Events;

/// <summary>
/// Implementation of Event service
/// </summary>
public class EventService : BaseTenantAggregateService<Event>, IEventService
{
    private readonly ILogger<EventService> _logger;
    private readonly IEventManagementService _eventManagementService;

    public EventService(
        HopeDbContext context, 
        ITenantContext tenantContext,
        ILogger<EventService> logger,
        IEventManagementService eventManagementService) 
        : base(context, tenantContext)
    {
        _logger = logger;
        _eventManagementService = eventManagementService;
    }

    public async Task<Event?> GetByEventNumberAsync(string eventNumber, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(e => e.EventSpace)
            .Include(e => e.Organizer)
            .Include(e => e.EventServices)
            .Include(e => e.Attendees)
            .Include(e => e.Equipment)
            .Include(e => e.Payments)
            .FirstOrDefaultAsync(e => e.EventNumber == eventNumber, cancellationToken);
    }

    public async Task<IEnumerable<Event>> GetByHotelAsync(Guid hotelId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(e => e.EventSpace)
            .Include(e => e.Organizer)
            .Where(e => e.HotelId == hotelId)
            .OrderBy(e => e.StartDateTime)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Event>> GetByDateRangeAsync(Guid hotelId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(e => e.EventSpace)
            .Include(e => e.Organizer)
            .Where(e => e.HotelId == hotelId && 
                       e.StartDateTime >= startDate && 
                       e.EndDateTime <= endDate)
            .OrderBy(e => e.StartDateTime)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Event>> GetByStatusAsync(Guid hotelId, EventStatus status, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(e => e.EventSpace)
            .Include(e => e.Organizer)
            .Where(e => e.HotelId == hotelId && e.Status == status)
            .OrderBy(e => e.StartDateTime)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Event>> GetUpcomingEventsAsync(Guid hotelId, int days = 30, CancellationToken cancellationToken = default)
    {
        var cutoffDate = DateTime.UtcNow.AddDays(days);
        return await _dbSet
            .Include(e => e.EventSpace)
            .Include(e => e.Organizer)
            .Where(e => e.HotelId == hotelId && 
                       e.StartDateTime >= DateTime.UtcNow && 
                       e.StartDateTime <= cutoffDate &&
                       e.Status != EventStatus.Cancelled)
            .OrderBy(e => e.StartDateTime)
            .ToListAsync(cancellationToken);
    }

    public override async Task<Event> CreateAsync(Event eventEntity, CancellationToken cancellationToken = default)
    {
        // Generate event number if not provided
        if (string.IsNullOrEmpty(eventEntity.EventNumber))
        {
            eventEntity.EventNumber = _eventManagementService.GenerateEventNumber(
                eventEntity.HotelId, eventEntity.Type, eventEntity.StartDateTime);
        }

        // Validate scheduling using domain service
        var schedulingResult = await _eventManagementService.ValidateEventSchedulingAsync(
            eventEntity.EventSpaceId, eventEntity.StartDateTime, eventEntity.EndDateTime);

        if (!schedulingResult.IsAvailable)
        {
            throw new InvalidOperationException($"Event space is not available: {string.Join(", ", schedulingResult.Conflicts)}");
        }

        // Add domain event
        eventEntity.AddDomainEvent(new EventCreatedEvent(
            eventEntity.Id, eventEntity.EventNumber, eventEntity.Name, eventEntity.EventSpaceId,
            eventEntity.StartDateTime, eventEntity.EndDateTime, eventEntity.ExpectedAttendees));

        return await base.CreateAsync(eventEntity, cancellationToken);
    }

    public async Task<Event> ConfirmEventAsync(Guid eventId, CancellationToken cancellationToken = default)
    {
        var eventEntity = await GetByIdAsync(eventId, cancellationToken);
        if (eventEntity == null)
            throw new InvalidOperationException($"Event with ID {eventId} not found");

        eventEntity.ConfirmEvent();
        return await UpdateAsync(eventEntity, cancellationToken);
    }

    public async Task<Event> StartEventAsync(Guid eventId, CancellationToken cancellationToken = default)
    {
        var eventEntity = await GetByIdAsync(eventId, cancellationToken);
        if (eventEntity == null)
            throw new InvalidOperationException($"Event with ID {eventId} not found");

        eventEntity.StartEvent();
        return await UpdateAsync(eventEntity, cancellationToken);
    }

    public async Task<Event> CompleteEventAsync(Guid eventId, int actualAttendees, CancellationToken cancellationToken = default)
    {
        var eventEntity = await GetByIdAsync(eventId, cancellationToken);
        if (eventEntity == null)
            throw new InvalidOperationException($"Event with ID {eventId} not found");

        eventEntity.CompleteEvent(actualAttendees);
        return await UpdateAsync(eventEntity, cancellationToken);
    }

    public async Task<Event> CancelEventAsync(Guid eventId, string reason, Guid cancelledByUserId, CancellationToken cancellationToken = default)
    {
        var eventEntity = await GetByIdAsync(eventId, cancellationToken);
        if (eventEntity == null)
            throw new InvalidOperationException($"Event with ID {eventId} not found");

        eventEntity.CancelEvent(reason, cancelledByUserId);
        return await UpdateAsync(eventEntity, cancellationToken);
    }

    public async Task<IEnumerable<Event>> SearchEventsAsync(string searchTerm, Guid? hotelId = null, CancellationToken cancellationToken = default)
    {
        var query = _dbSet.Include(e => e.EventSpace).Include(e => e.Organizer).AsQueryable();

        if (hotelId.HasValue)
        {
            query = query.Where(e => e.HotelId == hotelId.Value);
        }

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var searchLower = searchTerm.ToLower();
            query = query.Where(e => 
                e.Name.ToLower().Contains(searchLower) ||
                e.EventNumber.ToLower().Contains(searchLower) ||
                e.Description.ToLower().Contains(searchLower) ||
                e.ContactPersonName.ToLower().Contains(searchLower));
        }

        return await query.OrderBy(e => e.StartDateTime).ToListAsync(cancellationToken);
    }

    public async Task<EventSchedulingResultDto> ValidateEventSchedulingAsync(EventSchedulingValidationRequestDto request, CancellationToken cancellationToken = default)
    {
        var result = await _eventManagementService.ValidateEventSchedulingAsync(
            request.EventSpaceId, request.StartDateTime, request.EndDateTime, request.ExcludeEventId);

        return new EventSchedulingResultDto
        {
            IsAvailable = result.IsAvailable,
            Conflicts = result.Conflicts,
            Warnings = result.Warnings,
            SuggestedAlternativeStart = result.SuggestedStart,
            SuggestedAlternativeEnd = result.SuggestedEnd
        };
    }

    public async Task<decimal> CalculateEventCostAsync(Guid eventId, CancellationToken cancellationToken = default)
    {
        var eventEntity = await _dbSet
            .Include(e => e.EventServices)
            .Include(e => e.Equipment)
            .FirstOrDefaultAsync(e => e.Id == eventId, cancellationToken);

        if (eventEntity == null)
            return 0;

        return _eventManagementService.CalculateTotalEventCost(eventEntity, eventEntity.EventServices, eventEntity.Equipment);
    }
}