using System.ComponentModel.DataAnnotations;

namespace Hope.Application.DTOs.Requests;

/// <summary>
/// Request DTO for creating a new organization
/// </summary>
public class CreateOrganizationRequestDto
{
    /// <summary>
    /// Unique organization name (used as identifier)
    /// </summary>
    [Required]
    [StringLength(50, MinimumLength = 2)]
    [RegularExpression(@"^[a-zA-Z0-9_-]+$", ErrorMessage = "Organization name can only contain letters, numbers, hyphens, and underscores")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Display name for the organization
    /// </summary>
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>
    /// Organization description
    /// </summary>
    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Primary contact email
    /// </summary>
    [Required]
    [EmailAddress]
    [StringLength(255)]
    public string ContactEmail { get; set; } = string.Empty;

    /// <summary>
    /// Primary contact phone number
    /// </summary>
    [Phone]
    [StringLength(20)]
    public string ContactPhone { get; set; } = string.Empty;

    /// <summary>
    /// Organization website URL
    /// </summary>
    [Url]
    [StringLength(255)]
    public string? Website { get; set; }

    /// <summary>
    /// Time zone identifier (e.g., "UTC", "America/New_York")
    /// </summary>
    [StringLength(50)]
    public string? TimeZone { get; set; }

    /// <summary>
    /// Currency code (e.g., "USD", "EUR")
    /// </summary>
    [StringLength(3)]
    [RegularExpression(@"^[A-Z]{3}$", ErrorMessage = "Currency must be a 3-letter uppercase code")]
    public string? Currency { get; set; }

    /// <summary>
    /// Language code (e.g., "en-US", "es-ES")
    /// </summary>
    [StringLength(10)]
    public string? Language { get; set; }

    /// <summary>
    /// Street address
    /// </summary>
    [StringLength(255)]
    public string? Address { get; set; }

    /// <summary>
    /// City
    /// </summary>
    [StringLength(100)]
    public string? City { get; set; }

    /// <summary>
    /// State or province
    /// </summary>
    [StringLength(100)]
    public string? State { get; set; }

    /// <summary>
    /// Country
    /// </summary>
    [StringLength(100)]
    public string? Country { get; set; }

    /// <summary>
    /// Postal/ZIP code
    /// </summary>
    [StringLength(20)]
    public string? PostalCode { get; set; }
}

/// <summary>
/// Request DTO for updating organization
/// </summary>
public class UpdateOrganizationRequestDto
{
    [Required]
    [StringLength(100)]
    public string DisplayName { get; set; } = string.Empty;

    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string ContactEmail { get; set; } = string.Empty;

    [Phone]
    public string ContactPhone { get; set; } = string.Empty;

    [Required]
    public string TimeZone { get; set; } = string.Empty;

    [Required]
    [StringLength(3)]
    public string Currency { get; set; } = string.Empty;

    [Url]
    [StringLength(255)]
    public string? Website { get; set; }

    [StringLength(255)]
    public string? Address { get; set; }

    [StringLength(100)]
    public string? City { get; set; }

    [StringLength(100)]
    public string? State { get; set; }

    [StringLength(100)]
    public string? Country { get; set; }

    [StringLength(20)]
    public string? PostalCode { get; set; }
}