using System.ComponentModel.DataAnnotations;

namespace Hope.Application.DTOs.Requests;

/// <summary>
/// Request DTO for updating user
/// </summary>
public class UpdateUserRequestDto
{
    [Required]
    [StringLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string LastName { get; set; } = string.Empty;

    [Phone]
    public string PhoneNumber { get; set; } = string.Empty;

    public List<Guid> RoleIds { get; set; } = new();
}