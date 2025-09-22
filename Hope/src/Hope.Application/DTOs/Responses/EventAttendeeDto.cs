using Hope.Core.Entities;

namespace Hope.Application.DTOs.Responses;

/// <summary>
/// Response DTO for event attendee (simplified for seating arrangements)
/// </summary>
public class EventAttendeeDto
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public AttendeeStatus Status { get; set; }
    public bool IsVip { get; set; }
    public bool IsKeynoteSpeaker { get; set; }
    public string DietaryRestrictions { get; set; } = string.Empty;
    public string SpecialNeeds { get; set; } = string.Empty;
}