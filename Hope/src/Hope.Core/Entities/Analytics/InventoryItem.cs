using Hope.Core.Common;

namespace Hope.Core.Entities.Analytics;

/// <summary>
/// Inventory item entity for hotel supply management
/// </summary>
public class InventoryItem : AuditableEntity
{
    public Guid HotelId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string SKU { get; set; } = string.Empty;
    public int CurrentStock { get; set; }
    public int MinimumStock { get; set; }
    public int MaximumStock { get; set; }
    public decimal UnitCost { get; set; }
    public string Supplier { get; set; } = string.Empty;
    public DateTime LastRestocked { get; set; }
    public DateTime? ExpiryDate { get; set; }
    
    // Navigation properties
    public Hotel Hotel { get; set; } = null!;
    public ICollection<InventoryTransaction> Transactions { get; set; } = new List<InventoryTransaction>();
}