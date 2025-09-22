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

// Use alias to avoid naming conflicts
using EventEquipmentStatusEnum = Hope.Core.Entities.Events.EventEquipmentStatus;

namespace Hope.Infrastructure.Services.Events;

/// <summary>
/// Implementation of EventEquipment service
/// </summary>
public class EventEquipmentService : BaseService<EventEquipment>, IEventEquipmentService
{
    private readonly ILogger<EventEquipmentService> _logger;
    private readonly IEventManagementService _eventManagementService;

    public EventEquipmentService(
        HopeDbContext context,
        ILogger<EventEquipmentService> logger,
        IEventManagementService eventManagementService) 
        : base(context)
    {
        _logger = logger;
        _eventManagementService = eventManagementService;
    }

    public async Task<IEnumerable<EventEquipment>> GetByEventAsync(Guid eventId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(ee => ee.Equipment)
            .Where(ee => ee.EventId == eventId)
            .OrderBy(ee => ee.EquipmentName)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<EventSpaceEquipment>> GetAvailableEquipmentAsync(Guid eventSpaceId, DateTime startDateTime, DateTime endDateTime, CancellationToken cancellationToken = default)
    {
        return await _context.EventSpaceEquipment
            .Where(ese => ese.EventSpaceId == eventSpaceId && ese.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<EventEquipment> DeliverEquipmentAsync(Guid equipmentId, CancellationToken cancellationToken = default)
    {
        var equipment = await GetByIdAsync(equipmentId, cancellationToken);
        if (equipment == null)
            throw new InvalidOperationException($"Event equipment with ID {equipmentId} not found");

        equipment.Status = EventEquipmentStatusEnum.Delivered;
        equipment.DeliveredAt = DateTime.UtcNow;
        return await UpdateAsync(equipment, cancellationToken);
    }

    public async Task<EventEquipment> SetupEquipmentAsync(Guid equipmentId, CancellationToken cancellationToken = default)
    {
        var equipment = await GetByIdAsync(equipmentId, cancellationToken);
        if (equipment == null)
            throw new InvalidOperationException($"Event equipment with ID {equipmentId} not found");

        equipment.Status = EventEquipmentStatusEnum.Setup;
        return await UpdateAsync(equipment, cancellationToken);
    }

    public async Task<EventEquipment> ReturnEquipmentAsync(Guid equipmentId, string condition, CancellationToken cancellationToken = default)
    {
        var equipment = await GetByIdAsync(equipmentId, cancellationToken);
        if (equipment == null)
            throw new InvalidOperationException($"Event equipment with ID {equipmentId} not found");

        equipment.Status = EventEquipmentStatusEnum.Returned;
        equipment.Condition = condition;
        equipment.PickedUpAt = DateTime.UtcNow;
        return await UpdateAsync(equipment, cancellationToken);
    }

    public async Task<decimal> CalculateEquipmentCostAsync(Guid eventId, CancellationToken cancellationToken = default)
    {
        var equipment = await GetByEventAsync(eventId, cancellationToken);
        return equipment.Sum(e => e.RentalCost * e.Quantity);
    }

    public async Task<IEnumerable<EquipmentRecommendationDto>> GetEquipmentRecommendationsAsync(EquipmentRecommendationRequestDto request, CancellationToken cancellationToken = default)
    {
        var eventSpace = await _context.EventSpaces.FindAsync(request.EventSpaceId);
        if (eventSpace == null)
            throw new InvalidOperationException($"Event space with ID {request.EventSpaceId} not found");

        var recommendations = _eventManagementService.RecommendEquipment(eventSpace, request.EventType, request.AttendeeCount);

        return recommendations.Select(r => new EquipmentRecommendationDto
        {
            EquipmentName = r.Name,
            Category = r.Category,
            RecommendedQuantity = r.Quantity,
            IsEssential = r.IsEssential,
            EstimatedCost = r.Cost,
            Justification = r.Justification
        });
    }
}