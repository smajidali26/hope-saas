using Hope.Core.Entities.SaaS;

namespace Hope.Application.DTOs.Responses;

/// <summary>
/// Response DTO for subscription data
/// </summary>
public class SubscriptionResponseDto
{
    public Guid Id { get; set; }
    public string Status { get; set; } = string.Empty;
    public string PlanName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string BillingPeriod { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public DateTime? TrialEndDate { get; set; }
    public DateTime? NextBillingDate { get; set; }
    public bool AutoRenew { get; set; }
    public PaymentMethodResponseDto? PaymentMethod { get; set; }

    public static SubscriptionResponseDto FromEntity(Subscription subscription)
    {
        return new SubscriptionResponseDto
        {
            Id = subscription.Id,
            Status = subscription.Status.ToString(),
            PlanName = subscription.SubscriptionPlan?.Name ?? "",
            Amount = subscription.SubscriptionPlan?.Price ?? 0,
            Currency = subscription.Currency,
            BillingPeriod = subscription.SubscriptionPlan?.BillingPeriod.ToString() ?? "",
            StartDate = subscription.StartDate,
            EndDate = subscription.EndDate,
            TrialEndDate = subscription.TrialEndDate,
            NextBillingDate = subscription.NextBillingDate,
            AutoRenew = subscription.AutoRenew
        };
    }
}