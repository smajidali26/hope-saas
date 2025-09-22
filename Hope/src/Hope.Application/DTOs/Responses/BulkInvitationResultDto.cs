namespace Hope.Application.DTOs.Responses;

/// <summary>
/// Response DTO for bulk invitation results
/// </summary>
public class BulkInvitationResultDto
{
    public int TotalInvitations { get; set; }
    public int SuccessfulInvitations { get; set; }
    public int FailedInvitations { get; set; }
    public List<string> Errors { get; set; } = new();
    public List<AttendeeInvitationStatusDto> InvitationStatuses { get; set; } = new();
}