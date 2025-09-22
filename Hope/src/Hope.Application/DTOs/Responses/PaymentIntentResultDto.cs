namespace Hope.Application.DTOs.Responses;

/// <summary>
/// Payment intent result response model
/// </summary>
public class PaymentIntentResultDto
{
    public bool Success { get; set; }
    public string PaymentIntentId { get; set; } = "";
    public string ClientSecret { get; set; } = "";
    public string Status { get; set; } = "";
    public string? ErrorMessage { get; set; }
}