using Hope.Core.Common;
using Hope.Core.Entities;

namespace Hope.Core.Entities.Analytics;

/// <summary>
/// Inventory transaction entity for tracking inventory changes
/// </summary>
public class InventoryTransaction : AuditableEntity
{
    public Guid InventoryItemId { get; set; }
    public InventoryTransactionType Type { get; set; }
    public int Quantity { get; set; }
    public string Reason { get; set; } = string.Empty;
    public Guid? StaffId { get; set; }
    public DateTime TransactionDate { get; set; }
    
    // Navigation properties
    public InventoryItem InventoryItem { get; set; } = null!;
    public Staff? Staff { get; set; }
}