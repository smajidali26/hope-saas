namespace Hope.Application.DTOs.Responses;

/// <summary>
/// Stripe subscription information response model
/// </summary>
public class StripeSubscriptionInfoDto
{
    public string Id { get; set; } = "";
    public string CustomerId { get; set; } = "";
    public string Status { get; set; } = "";
    public DateTime CurrentPeriodStart { get; set; }
    public DateTime CurrentPeriodEnd { get; set; }
    public DateTime? TrialEnd { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "";
    public string? PriceId { get; set; }
}