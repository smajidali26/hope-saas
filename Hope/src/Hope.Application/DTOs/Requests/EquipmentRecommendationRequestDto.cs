using Hope.Core.Entities;

namespace Hope.Application.DTOs.Requests;

/// <summary>
/// Request DTO for equipment recommendations
/// </summary>
public class EquipmentRecommendationRequestDto
{
    public Guid EventSpaceId { get; set; }
    public EventType EventType { get; set; }
    public int AttendeeCount { get; set; }
    public List<string> SpecialRequirements { get; set; } = new();
}