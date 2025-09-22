using Hope.Core.Entities;

namespace Hope.Application.DTOs.Requests;

/// <summary>
/// Request DTO for event space layout recommendation
/// </summary>
public class EventSpaceLayoutRequestDto
{
    public Guid EventSpaceId { get; set; }
    public int AttendeeCount { get; set; }
    public EventType EventType { get; set; }
}