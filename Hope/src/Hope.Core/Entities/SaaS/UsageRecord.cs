using Hope.Core.Common;

namespace Hope.Core.Entities.SaaS;

/// <summary>
/// Usage tracking entity for metered billing and analytics
/// </summary>
public class UsageRecord : AuditableEntity
{
    public Guid SubscriptionId { get; set; }
    public string MetricName { get; set; } = string.Empty; // e.g., "api_calls", "rooms_managed", "users_active"
    public int Quantity { get; set; }
    public DateTime RecordedAt { get; set; }
    public string? Metadata { get; set; } = "{}"; // JSON additional data
    
    // Navigation properties
    public Subscription Subscription { get; set; } = null!;
}