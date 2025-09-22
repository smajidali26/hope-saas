using System.ComponentModel.DataAnnotations;

namespace Hope.Application.DTOs.Requests;

/// <summary>
/// Request DTO for creating subscription
/// </summary>
public class CreateSubscriptionRequestDto
{
    [Required]
    public Guid PlanId { get; set; }

    [Required]
    public string PaymentMethodId { get; set; } = string.Empty;

    public int TrialDays { get; set; } = 0;
}