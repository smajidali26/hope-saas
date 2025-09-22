using Hope.Core.Entities.Events;
using Hope.Core.Entities;
using Hope.Application.DTOs.Requests;
using Hope.Application.DTOs.Responses;

namespace Hope.Application.Common.Interfaces.Events;

/// <summary>
/// Application service interface for EventEquipment management
/// </summary>
public interface IEventEquipmentService
{
    Task<EventEquipment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<EventEquipment>> GetByEventAsync(Guid eventId, CancellationToken cancellationToken = default);
    Task<IEnumerable<EventSpaceEquipment>> GetAvailableEquipmentAsync(Guid eventSpaceId, DateTime startDateTime, DateTime endDateTime, CancellationToken cancellationToken = default);
    Task<EventEquipment> CreateAsync(EventEquipment equipment, CancellationToken cancellationToken = default);
    Task<EventEquipment> UpdateAsync(EventEquipment equipment, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<EventEquipment> DeliverEquipmentAsync(Guid equipmentId, CancellationToken cancellationToken = default);
    Task<EventEquipment> SetupEquipmentAsync(Guid equipmentId, CancellationToken cancellationToken = default);
    Task<EventEquipment> ReturnEquipmentAsync(Guid equipmentId, string condition, CancellationToken cancellationToken = default);
    Task<decimal> CalculateEquipmentCostAsync(Guid eventId, CancellationToken cancellationToken = default);
    Task<IEnumerable<EquipmentRecommendationDto>> GetEquipmentRecommendationsAsync(EquipmentRecommendationRequestDto request, CancellationToken cancellationToken = default);
}