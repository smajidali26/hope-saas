using Hope.Application.Common.Interfaces.SaaS;
using Hope.Core.Entities;
using Hope.Core.Entities.SaaS;
using Hope.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hope.Infrastructure.Services.SaaS;

public class SubscriptionService : BaseAggregateService<Subscription>, ISubscriptionService
{
    private readonly ILogger<SubscriptionService> _logger;

    public SubscriptionService(HopeDbContext context, ILogger<SubscriptionService> logger) : base(context)
    {
        _logger = logger;
    }

    public override async Task<Subscription?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Subscriptions
            .Include(s => s.Organization)
            .Include(s => s.SubscriptionPlan)
            .Include(s => s.Invoices)
            .Include(s => s.UsageRecords)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    public async Task<Subscription?> GetActiveByOrganizationIdAsync(Guid organizationId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(organizationId.ToString(), nameof(organizationId));

        return await _context.Subscriptions
            .Include(s => s.SubscriptionPlan)
            .Where(s => s.OrganizationId == organizationId && s.Status == SubscriptionStatus.Active)
            .OrderByDescending(s => s.StartDate)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Subscription?> GetCurrentByOrganizationIdAsync(Guid organizationId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(organizationId.ToString(), nameof(organizationId));

        return await _context.Subscriptions
            .Include(s => s.SubscriptionPlan)
            .Where(s => s.OrganizationId == organizationId && 
                       (s.Status == SubscriptionStatus.Active || s.Status == SubscriptionStatus.Trial))
            .OrderByDescending(s => s.StartDate)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IEnumerable<Subscription>> GetByOrganizationIdAsync(Guid organizationId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(organizationId.ToString(), nameof(organizationId));

        return await _context.Subscriptions
            .Include(s => s.SubscriptionPlan)
            .Where(s => s.OrganizationId == organizationId)
            .OrderByDescending(s => s.StartDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<SubscriptionPlan>> GetAvailablePlansAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SubscriptionPlans
            .Where(p => p.IsActive && p.IsPublic)
            .OrderBy(p => p.SortOrder)
            .ThenBy(p => p.Price)
            .ToListAsync(cancellationToken);
    }

    public async Task<object> GetUsageAnalyticsAsync(Guid organizationId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(organizationId.ToString(), nameof(organizationId));

        var subscription = await GetCurrentByOrganizationIdAsync(organizationId, cancellationToken);
        if (subscription?.SubscriptionPlan == null)
        {
            return new
            {
                Message = "No active subscription found",
                HasSubscription = false
            };
        }

        // Get current usage counts
        var hotelCount = await _context.Hotels.CountAsync(h => h.OrganizationId == organizationId, cancellationToken);
        var userCount = await _context.Users.CountAsync(u => u.OrganizationId == organizationId, cancellationToken);
        var roomCount = await _context.Rooms
            .Where(r => r.Hotel.OrganizationId == organizationId)
            .CountAsync(cancellationToken);

        return new
        {
            subscription.SubscriptionPlan.Name,
            subscription.Status,
            subscription.StartDate,
            subscription.EndDate,
            subscription.NextBillingDate,
            Usage = new
            {
                Hotels = new { Current = hotelCount, Max = subscription.SubscriptionPlan.MaxHotels },
                Users = new { Current = userCount, Max = subscription.SubscriptionPlan.MaxUsers },
                Rooms = new { Current = roomCount, Max = subscription.SubscriptionPlan.MaxRooms }
            },
            Features = new
            {
                subscription.SubscriptionPlan.HasAdvancedAnalytics,
                subscription.SubscriptionPlan.HasAIFeatures,
                subscription.SubscriptionPlan.HasEventManagement,
                subscription.SubscriptionPlan.HasInventoryManagement,
                subscription.SubscriptionPlan.HasApiAccess,
                subscription.SubscriptionPlan.HasCustomBranding,
                subscription.SubscriptionPlan.HasMultiLanguageSupport,
                subscription.SubscriptionPlan.HasPrioritySupport
            },
            BillingInfo = new
            {
                subscription.SubscriptionPlan.Price,
                subscription.SubscriptionPlan.Currency,
                subscription.SubscriptionPlan.BillingPeriod,
                subscription.AutoRenew
            }
        };
    }

    public async Task<Subscription> CreateTrialSubscriptionAsync(Guid organizationId, Guid planId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(organizationId.ToString(), nameof(organizationId));
        ArgumentException.ThrowIfNullOrEmpty(planId.ToString(), nameof(planId));

        var subscription = new Subscription
        {
            OrganizationId = organizationId,
            SubscriptionPlanId = planId,
            Status = SubscriptionStatus.Trial,
            StartDate = DateTime.UtcNow,
            EndDate = DateTime.UtcNow.AddDays(14), // 14-day trial
            TrialEndDate = DateTime.UtcNow.AddDays(14),
            AutoRenew = false, // Trials don't auto-renew by default
            Currency = "USD" // Default currency
        };

        var result = await CreateAsync(subscription, cancellationToken);
        
        _logger.LogInformation("Created trial subscription {SubscriptionId} for organization {OrganizationId} with plan {PlanId}", 
            result.Id, organizationId, planId);
        
        return result;
    }

    public async Task<Subscription> UpgradeSubscriptionAsync(Guid subscriptionId, Guid newPlanId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(subscriptionId.ToString(), nameof(subscriptionId));
        ArgumentException.ThrowIfNullOrEmpty(newPlanId.ToString(), nameof(newPlanId));

        var subscription = await GetByIdAsync(subscriptionId, cancellationToken);
        if (subscription == null)
            throw new InvalidOperationException($"Subscription {subscriptionId} not found");

        // Verify the new plan exists
        var newPlan = await _context.SubscriptionPlans.FindAsync(new object[] { newPlanId }, cancellationToken);
        if (newPlan == null)
            throw new InvalidOperationException($"Subscription plan {newPlanId} not found");

        var oldPlanId = subscription.SubscriptionPlanId;
        subscription.SubscriptionPlanId = newPlanId;
        subscription.Status = SubscriptionStatus.Active;
        subscription.NextBillingDate = DateTime.UtcNow.AddMonths(1); // Update billing cycle

        var result = await UpdateAsync(subscription, cancellationToken);
        
        _logger.LogInformation("Upgraded subscription {SubscriptionId} from plan {OldPlanId} to plan {NewPlanId}", 
            subscriptionId, oldPlanId, newPlanId);
        
        return result;
    }

    public async Task CancelSubscriptionAsync(Guid subscriptionId, string reason, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(subscriptionId.ToString(), nameof(subscriptionId));
        ArgumentException.ThrowIfNullOrWhiteSpace(reason, nameof(reason));

        var subscription = await GetByIdAsync(subscriptionId, cancellationToken);
        if (subscription == null)
            throw new InvalidOperationException($"Subscription {subscriptionId} not found");

        if (subscription.Status == SubscriptionStatus.Cancelled)
        {
            _logger.LogWarning("Subscription {SubscriptionId} is already cancelled", subscriptionId);
            return;
        }

        subscription.Status = SubscriptionStatus.Cancelled;
        subscription.CancelledAt = DateTime.UtcNow;
        subscription.CancellationReason = reason;
        subscription.AutoRenew = false;

        await UpdateAsync(subscription, cancellationToken);
        
        _logger.LogInformation("Cancelled subscription {SubscriptionId} with reason: {Reason}", 
            subscriptionId, reason);
    }

    public async Task<bool> ValidateFeatureAccessAsync(Guid organizationId, string featureName, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(organizationId.ToString(), nameof(organizationId));
        ArgumentException.ThrowIfNullOrWhiteSpace(featureName, nameof(featureName));

        var subscription = await GetActiveByOrganizationIdAsync(organizationId, cancellationToken);
        if (subscription?.SubscriptionPlan == null)
        {
            _logger.LogWarning("No active subscription found for organization {OrganizationId} when validating feature access for {FeatureName}", 
                organizationId, featureName);
            return false;
        }

        // Check feature based on plan
        var hasAccess = featureName switch
        {
            "AdvancedAnalytics" => subscription.SubscriptionPlan.HasAdvancedAnalytics,
            "AIFeatures" => subscription.SubscriptionPlan.HasAIFeatures,
            "EventManagement" => subscription.SubscriptionPlan.HasEventManagement,
            "InventoryManagement" => subscription.SubscriptionPlan.HasInventoryManagement,
            "MultiLanguageSupport" => subscription.SubscriptionPlan.HasMultiLanguageSupport,
            "ApiAccess" => subscription.SubscriptionPlan.HasApiAccess,
            "CustomBranding" => subscription.SubscriptionPlan.HasCustomBranding,
            "PrioritySupport" => subscription.SubscriptionPlan.HasPrioritySupport,
            _ => false
        };

        if (!hasAccess)
        {
            _logger.LogDebug("Feature access denied for organization {OrganizationId} and feature {FeatureName}. Plan: {PlanName}", 
                organizationId, featureName, subscription.SubscriptionPlan.Name);
        }

        return hasAccess;
    }

    public async Task<bool> ValidateUsageLimitAsync(Guid organizationId, string limitType, int currentUsage, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(organizationId.ToString(), nameof(organizationId));
        ArgumentException.ThrowIfNullOrWhiteSpace(limitType, nameof(limitType));
        ArgumentOutOfRangeException.ThrowIfNegative(currentUsage, nameof(currentUsage));

        var subscription = await GetActiveByOrganizationIdAsync(organizationId, cancellationToken);
        if (subscription?.SubscriptionPlan == null)
        {
            _logger.LogWarning("No active subscription found for organization {OrganizationId} when validating usage limit for {LimitType}", 
                organizationId, limitType);
            return false;
        }

        var isWithinLimit = limitType switch
        {
            "Hotels" => subscription.SubscriptionPlan.MaxHotels == null || currentUsage < subscription.SubscriptionPlan.MaxHotels,
            "Users" => subscription.SubscriptionPlan.MaxUsers == null || currentUsage < subscription.SubscriptionPlan.MaxUsers,
            "Rooms" => subscription.SubscriptionPlan.MaxRooms == null || currentUsage < subscription.SubscriptionPlan.MaxRooms,
            // Future extensibility: These could be added to the SubscriptionPlan entity
            // "Reservations" => currentUsage < subscription.SubscriptionPlan.MaxReservationsPerMonth,
            // "Events" => currentUsage < subscription.SubscriptionPlan.MaxEventsPerMonth,
            _ => true // Default to allowing if limit type is not recognized
        };

        if (!isWithinLimit)
        {
            _logger.LogWarning("Usage limit exceeded for organization {OrganizationId}. Limit type: {LimitType}, Current usage: {CurrentUsage}, Max allowed: {MaxAllowed}", 
                organizationId, limitType, currentUsage, GetMaxUsageForLimitType(subscription.SubscriptionPlan, limitType));
        }

        return isWithinLimit;
    }

    private static int GetMaxUsageForLimitType(SubscriptionPlan plan, string limitType) =>
        limitType switch
        {
            "Hotels" => plan.MaxHotels ?? int.MaxValue,
            "Users" => plan.MaxUsers ?? int.MaxValue,
            "Rooms" => plan.MaxRooms ?? int.MaxValue,
            _ => -1 // Unknown limit type
        };
}