using Hope.Core.Common;
using Hope.Core.Entities;

namespace Hope.Core.Entities.SaaS;

/// <summary>
/// Invoice entity for billing and payment tracking
/// </summary>
public class Invoice : AuditableEntity
{
    public Guid OrganizationId { get; set; }
    public Guid SubscriptionId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public string ExternalInvoiceId { get; set; } = string.Empty; // Stripe/PayPal ID
    public InvoiceStatus Status { get; set; }
    public DateTime IssueDate { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? PaidDate { get; set; }
    
    // Amount breakdown
    public decimal SubTotal { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal DiscountAmount { get; set; } = 0;
    public decimal CreditAmount { get; set; } = 0;
    public decimal TotalAmount { get; set; }
    public decimal TaxRate { get; set; } = 0;
    
    public string Currency { get; set; } = "USD";
    
    // Payment details
    public string? PaymentMethod { get; set; }
    public string? PaymentMethodId { get; set; }
    public string? PaymentTransactionId { get; set; }
    public string? PaymentReference { get; set; }
    public string? FailureReason { get; set; }
    
    // Billing period
    public DateTime BillingPeriodStart { get; set; }
    public DateTime BillingPeriodEnd { get; set; }
    
    public string Notes { get; set; } = string.Empty;
    
    // Navigation properties
    public Organization Organization { get; set; } = null!;
    public Subscription Subscription { get; set; } = null!;
    public ICollection<InvoiceLineItem> LineItems { get; set; } = new List<InvoiceLineItem>();
}

/// <summary>
/// Invoice line item for detailed billing breakdown
/// </summary>
public class InvoiceLineItem : AuditableEntity
{
    public Guid InvoiceId { get; set; }
    public string Description {get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
    public DateTime? PeriodStart { get; set; }
    public DateTime? PeriodEnd { get; set; }
    
    // Navigation properties
    public Invoice Invoice { get; set; } = null!;
}