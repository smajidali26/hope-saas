using Hope.Core.Entities;

namespace Hope.Application.DTOs.Requests;

/// <summary>
/// Request DTO for attendee registration information
/// </summary>
public class AttendeeRegistrationRequestDto
{
    public AttendeeStatus AttendeeType { get; set; }
    public bool IsEarlyBird { get; set; }
    public bool IsGroupRegistration { get; set; }
    public int GroupSize { get; set; }
    public List<string> SelectedSessions { get; set; } = new();
    public Dictionary<string, string> AdditionalPreferences { get; set; } = new();
}