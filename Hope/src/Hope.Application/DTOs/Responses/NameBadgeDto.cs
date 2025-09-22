namespace Hope.Application.DTOs.Responses;

/// <summary>
/// Response DTO for name badges
/// </summary>
public class NameBadgeDto
{
    public string DisplayName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public string BadgeColor { get; set; } = string.Empty;
    public bool IsVip { get; set; }
    public bool IsSpeaker { get; set; }
    public string QrCode { get; set; } = string.Empty;
}