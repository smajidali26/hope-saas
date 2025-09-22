namespace Hope.Application.DTOs.Responses;

/// <summary>
/// Payment result response model
/// </summary>
public class PaymentResultDto
{
    public bool Success { get; set; }
    public string PaymentId { get; set; } = "";
    public string TransactionId { get; set; } = "";
    public string Status { get; set; } = "";
    public string? ErrorMessage { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "";
    public DateTime ProcessedAt { get; set; }
}