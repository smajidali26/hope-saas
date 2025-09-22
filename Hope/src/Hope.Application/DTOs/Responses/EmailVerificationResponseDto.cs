namespace Hope.Application.DTOs.Responses;

/// <summary>
/// Response DTO for email verification result
/// </summary>
public class EmailVerificationResponseDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
}