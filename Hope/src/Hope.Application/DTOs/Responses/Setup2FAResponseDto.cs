namespace Hope.Application.DTOs.Responses;

/// <summary>
/// Response DTO for 2FA setup
/// </summary>
public class Setup2FAResponseDto
{
    public string Secret { get; set; } = string.Empty;
    public string QrCodeUrl { get; set; } = string.Empty;
    public List<string> RecoveryCodes { get; set; } = new();
}