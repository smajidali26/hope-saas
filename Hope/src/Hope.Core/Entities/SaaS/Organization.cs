using Hope.Core.Common;

namespace Hope.Core.Entities.SaaS;

/// <summary>
/// Organization entity representing a SaaS tenant (hotel chain/company)
/// </summary>
public class Organization : AuditableEntity, IAggregateRoot
{
    private readonly List<IDomainEvent> _domainEvents = new();
    
    public string Name { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Website { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public string BillingEmail { get; set; } = string.Empty;
    public string? LogoUrl { get; set; } = string.Empty;
    public string TimeZone { get; set; } = "UTC";
    public string Currency { get; set; } = "USD";
    public string Language { get; set; } = "en-US";
    public OrganizationStatus Status { get; set; } = OrganizationStatus.Active;
    public DateTime? TrialEndDate { get; set; }
    public bool IsTrialActive => TrialEndDate.HasValue && TrialEndDate.Value > DateTime.UtcNow;
    
    // Address Information
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    
    // Subscription Information
    public Guid? SubscriptionId { get; set; }
    
    // Settings
    public string Settings { get; set; } = "{}"; // JSON configuration
    public string Features { get; set; } = "{}"; // JSON feature flags
    
    // Navigation properties
    public ICollection<Hotel> Hotels { get; set; } = new List<Hotel>();
    public ICollection<User> Users { get; set; } = new List<User>();
    public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
    public Subscription? CurrentSubscription { get; set; }

    // IAggregateRoot implementation
    public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();
    
    public void AddDomainEvent(IDomainEvent eventItem)
    {
        _domainEvents.Add(eventItem);
    }
    
    public void RemoveDomainEvent(IDomainEvent eventItem)
    {
        _domainEvents.Remove(eventItem);
    }
    
    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }
}