using System.ComponentModel.DataAnnotations;

namespace Hope.Application.DTOs.Requests;

/// <summary>
/// Request DTO for updating subscription
/// </summary>
public class UpdateSubscriptionRequestDto
{
    [Required]
    public Guid NewPlanId { get; set; }

    public bool ProrateBilling { get; set; } = true;
}