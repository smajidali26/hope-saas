using System.ComponentModel.DataAnnotations;

namespace Hope.Application.DTOs.Requests;

/// <summary>
/// Update subscription request for payment gateway
/// </summary>
public class UpdateGatewaySubscriptionRequestDto
{
    [Required]
    public string SubscriptionId { get; set; } = "";

    public string? NewPriceId { get; set; }

    public bool ProrateBilling { get; set; } = true;

    public Dictionary<string, string> Metadata { get; set; } = new();
}