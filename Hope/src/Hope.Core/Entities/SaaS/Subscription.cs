using Hope.Core.Common;
using Hope.Core.Entities;

namespace Hope.Core.Entities.SaaS;

/// <summary>
/// Organization subscription entity - aggregate root for subscription management
/// </summary>
public class Subscription : AuditableEntity, IAggregateRoot
{
    private readonly List<IDomainEvent> _domainEvents = new();
    
    public Guid OrganizationId { get; set; }
    public Guid SubscriptionPlanId { get; set; }
    public string ExternalSubscriptionId { get; set; } = string.Empty; // Stripe/PayPal Subscription ID
    public string ExternalCustomerId { get; set; } = string.Empty; // Stripe/PayPal Customer ID
    public SubscriptionStatus Status { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    
    // Trial management
    public DateTime? TrialStartDate { get; set; }
    public DateTime? TrialEndDate { get; set; }
    public bool IsInTrial { get; set; } = false;
    
    // Billing
    public DateTime? NextBillingDate { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "USD";
    public BillingPeriod BillingPeriod { get; set; }
    public bool AutoRenew { get; set; } = true;
    
    // Payment tracking
    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;
    public DateTime? LastPaymentDate { get; set; }
    public string? BillingEmail { get; set; }
    public string? PaymentMethod { get; set; }
    public string PaymentMethodId { get; set; } = string.Empty;
    
    // Discounts
    public decimal DiscountPercentage { get; set; } = 0;
    public decimal DiscountAmount { get; set; } = 0;
    
    // Cancellation
    public DateTime? CancelledAt { get; set; }
    public string? CancellationReason { get; set; }
    public Guid? CancelledBy { get; set; }
    
    public string Notes { get; set; } = string.Empty;
    
    // Usage tracking (these need to be added to database)
    public int CurrentHotelCount { get; set; }
    public int CurrentUserCount { get; set; }
    public int CurrentRoomCount { get; set; }
    
    // Navigation properties
    public Organization Organization { get; set; } = null!;
    public SubscriptionPlan SubscriptionPlan { get; set; } = null!;
    public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
    public ICollection<UsageRecord> UsageRecords { get; set; } = new List<UsageRecord>();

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