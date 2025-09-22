using Hope.Core.Common;

namespace Hope.Core.Entities;

/// <summary>
/// Service order entity for tracking service requests
/// </summary>
public class ServiceOrder : AuditableEntity
{
    public Guid ReservationId { get; set; }
    public Guid ServiceId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
    public DateTime OrderDate { get; set; }
    public ServiceOrderStatus Status { get; set; }
    public string Notes { get; set; } = string.Empty;
    
    // Navigation properties
    public Reservation Reservation { get; set; } = null!;
    public Service Service { get; set; } = null!;
}