namespace Hope.Application.DTOs.Responses;

/// <summary>
/// Subscription result response model
/// </summary>
public class SubscriptionResultDto
{
    public bool Success { get; set; }
    public string SubscriptionId { get; set; } = "";
    public string CustomerId { get; set; } = "";
    public string Status { get; set; } = "";
    public DateTime? CurrentPeriodStart { get; set; }
    public DateTime? CurrentPeriodEnd { get; set; }
    public DateTime? TrialEnd { get; set; }
    public string? ErrorMessage { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "";
}