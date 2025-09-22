using Hope.Core.Common;

namespace Hope.Core.Entities;

/// <summary>
/// Payment entity for tracking financial transactions
/// </summary>
public class Payment : AuditableEntity
{
    public Guid ReservationId { get; set; }
    public PaymentType PaymentType { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "USD";
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public string? TransactionId { get; set; }
    public string? PaymentReference { get; set; }
    public string? AuthorizationCode { get; set; }
    public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
    public DateTime? ProcessedDate { get; set; }
    public DateTime? RefundedDate { get; set; }
    public decimal RefundAmount { get; set; } = 0;
    public string? CardLast4Digits { get; set; }
    public string? CardType { get; set; }
    public string? PaymentGateway { get; set; }
    public string? GatewayTransactionId { get; set; }
    public string? GatewayResponse { get; set; }
    public string? FailureReason { get; set; }
    public string? Notes { get; set; }
    public Guid? ProcessedBy { get; set; }
    public Guid? RefundedBy { get; set; }
    public decimal TaxAmount { get; set; } = 0;
    public decimal FeeAmount { get; set; } = 0;
    public decimal NetAmount { get; set; }
    public decimal? ExchangeRate { get; set; }
    public decimal? OriginalAmount { get; set; }
    public string? OriginalCurrency { get; set; }
    
    // Compatibility property for legacy code
    public PaymentMethod Method 
    { 
        get => PaymentMethod; 
        set => PaymentMethod = value; 
    }
    
    // Navigation properties
    public Reservation Reservation { get; set; } = null!;
    public Staff? ProcessedByStaff { get; set; }
    public Staff? RefundedByStaff { get; set; }
}