using Hope.Core.Common;
using Hope.Core.Entities;

namespace Hope.Core.Entities.SaaS;

/// <summary>
/// Subscription plan entity defining available plans and their features
/// </summary>
public class SubscriptionPlan : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Currency { get; set; } = "USD";
    public BillingPeriod BillingPeriod { get; set; }
    
    // Feature limits - all nullable to match database schema
    public int? MaxHotels { get; set; }
    public int? MaxUsers { get; set; }
    public int? MaxRooms { get; set; }
    
    // Feature flags
    public bool HasAdvancedAnalytics { get; set; }
    public bool HasAIFeatures { get; set; }
    public bool HasEventManagement { get; set; }
    public bool HasInventoryManagement { get; set; }
    public bool HasMultiLanguageSupport { get; set; }
    public bool HasApiAccess { get; set; }
    public bool HasCustomBranding { get; set; }
    public bool HasPrioritySupport { get; set; }
    
    // Configuration
    public string Features { get; set; } = "{}"; // JSON feature configuration
    public string Limitations { get; set; } = "{}"; // JSON limitations
    public bool IsActive { get; set; } = true;
    public bool IsPublic { get; set; } = true;
    public int SortOrder { get; set; }
    
    // Navigation properties
    public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
}