namespace Hope.Application.DTOs.Responses;

/// <summary>
/// Response DTO for authentication token
/// </summary>
public class AuthenticationResponseDto
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public UserResponseDto User { get; set; } = null!;
    public OrganizationResponseDto Organization { get; set; } = null!;
}