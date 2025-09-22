using Hope.Core.Entities;
using Hope.Core.Entities.SaaS;

namespace Hope.Application.Common.Interfaces.Domain;

/// <summary>
/// Domain service for subscription and billing business logic
/// </summary>
public interface ISubscriptionDomainService
{
    /// <summary>
    /// Validates if organization can perform action based on subscription limits
    /// </summary>
    bool ValidateUsageLimit(Subscription subscription, string limitType, int currentUsage);
    
    /// <summary>
    /// Calculates prorated amount for subscription changes
    /// </summary>
    decimal CalculateProratedAmount(Subscription subscription, DateTime changeDate, decimal newAmount);
    
    /// <summary>
    /// Determines if feature is available for subscription plan
    /// </summary>
    bool IsFeatureAvailable(Subscription subscription, string featureName);
    
    /// <summary>
    /// Calculates next billing date based on subscription plan
    /// </summary>
    DateTime CalculateNextBillingDate(DateTime currentDate, Hope.Core.Entities.SaaS.BillingPeriod billingPeriod);
}