using System.ComponentModel.DataAnnotations;

namespace Hope.Application.DTOs.Requests;

/// <summary>
/// Payment method request for creating/updating payment methods
/// </summary>
public class PaymentMethodRequestDto
{
    [Required]
    public string Type { get; set; } = "card";

    public CardDetailsDto? Card { get; set; }

    public Dictionary<string, string> Metadata { get; set; } = new();
}