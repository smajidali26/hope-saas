using Hope.Core.Entities;

namespace Hope.Application.DTOs.Requests;

/// <summary>
/// Request DTO for event scheduling validation
/// </summary>
public class EventSchedulingValidationRequestDto
{
    public Guid EventSpaceId { get; set; }
    public DateTime StartDateTime { get; set; }
    public DateTime EndDateTime { get; set; }
    public Guid? ExcludeEventId { get; set; }
}