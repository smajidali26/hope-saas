namespace Hope.Application.DTOs.Responses;

/// <summary>
/// Response DTO for password reset result
/// </summary>
public class PasswordResetResponseDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
}