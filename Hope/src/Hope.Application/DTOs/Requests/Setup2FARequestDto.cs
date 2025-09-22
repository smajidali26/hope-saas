using System.ComponentModel.DataAnnotations;

namespace Hope.Application.DTOs.Requests;

/// <summary>
/// Request DTO for 2FA setup
/// </summary>
public class Setup2FARequestDto
{
    [Required]
    public string Password { get; set; } = string.Empty;
}