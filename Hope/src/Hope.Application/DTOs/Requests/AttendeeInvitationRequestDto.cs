namespace Hope.Application.DTOs.Requests;

/// <summary>
/// Request DTO for individual attendee invitation
/// </summary>
public class AttendeeInvitationRequestDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public bool IsVip { get; set; }
    public Dictionary<string, string> CustomFields { get; set; } = new();
}