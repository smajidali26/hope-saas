using System.ComponentModel.DataAnnotations;

namespace Hope.Application.DTOs.Requests;

/// <summary>
/// Request DTO for organization registration
/// </summary>
public class RegisterOrganizationRequestDto
{
    [Required]
    [StringLength(100)]
    public string OrganizationName { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string DisplayName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string ContactEmail { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string AdminFirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string AdminLastName { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 8)]
    public string AdminPassword { get; set; } = string.Empty;

    public string? TimeZone { get; set; }
    public string? Currency { get; set; }
}