using Hope.Core.Entities;

namespace Hope.Application.DTOs.Requests;

/// <summary>
/// Request DTO for catering requirements calculation
/// </summary>
public class CateringRequirementsRequestDto
{
    public Guid EventId { get; set; }
    public int AttendeeCount { get; set; }
    public List<string> DietaryRestrictions { get; set; } = new();
    public EventType EventType { get; set; }
}