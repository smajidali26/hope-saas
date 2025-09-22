using System.ComponentModel.DataAnnotations;

namespace Hope.Application.DTOs.Requests;

/// <summary>
/// Create subscription request for payment gateway
/// </summary>
public class CreateGatewaySubscriptionRequestDto
{
    [Required]
    public string CustomerId { get; set; } = "";

    [Required]
    public string PriceId { get; set; } = "";

    [Required]
    public string PaymentMethodId { get; set; } = "";

    [Range(0, 365)]
    public int TrialPeriodDays { get; set; } = 0;

    public Dictionary<string, string> Metadata { get; set; } = new();
}