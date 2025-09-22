namespace Hope.Application.DTOs.Responses;

/// <summary>
/// Response DTO for attendee invitation status
/// </summary>
public class AttendeeInvitationStatusDto
{
    public string Email { get; set; } = string.Empty;
    public bool Success { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;
    public Guid? AttendeeId { get; set; }
}