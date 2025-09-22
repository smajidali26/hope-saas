namespace Hope.Application.DTOs.Responses;

/// <summary>
/// Payment method result response model
/// </summary>
public class PaymentMethodResultDto
{
    public bool Success { get; set; }
    public string PaymentMethodId { get; set; } = "";
    public string Type { get; set; } = "";
    public CardDetailsResponseDto? Card { get; set; }
    public bool IsDefault { get; set; }
    public string? ErrorMessage { get; set; }
}