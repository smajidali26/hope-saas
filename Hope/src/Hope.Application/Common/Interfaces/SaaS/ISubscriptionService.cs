using Hope.Core.Entities.SaaS;

namespace Hope.Application.Common.Interfaces.SaaS;

/// <summary>
/// Subscription service interface for billing management
/// </summary>
public interface ISubscriptionService
{
    Task<Subscription?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Subscription?> GetActiveByOrganizationIdAsync(Guid organizationId, CancellationToken cancellationToken = default);
    Task<Subscription?> GetCurrentByOrganizationIdAsync(Guid organizationId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Subscription>> GetByOrganizationIdAsync(Guid organizationId, CancellationToken cancellationToken = default);
    Task<Subscription> CreateAsync(Subscription subscription, CancellationToken cancellationToken = default);
    Task<Subscription> CreateTrialSubscriptionAsync(Guid organizationId, Guid planId, CancellationToken cancellationToken = default);
    Task<Subscription> UpdateAsync(Subscription subscription, CancellationToken cancellationToken = default);
    Task<Subscription> UpgradeSubscriptionAsync(Guid subscriptionId, Guid newPlanId, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task CancelSubscriptionAsync(Guid subscriptionId, string reason, CancellationToken cancellationToken = default);
    Task<bool> ValidateFeatureAccessAsync(Guid organizationId, string featureName, CancellationToken cancellationToken = default);
    Task<bool> ValidateUsageLimitAsync(Guid organizationId, string limitType, int currentUsage, CancellationToken cancellationToken = default);
    
    // Additional methods needed by controller
    Task<IEnumerable<SubscriptionPlan>> GetAvailablePlansAsync(CancellationToken cancellationToken = default);
    Task<object> GetUsageAnalyticsAsync(Guid organizationId, CancellationToken cancellationToken = default);
}