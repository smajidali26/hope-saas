namespace Hope.Application.DTOs.Requests;

/// <summary>
/// Request DTO for bulk attendee invitations
/// </summary>
public class BulkInvitationRequestDto
{
    public Guid EventId { get; set; }
    public List<AttendeeInvitationRequestDto> Invitations { get; set; } = new();
}