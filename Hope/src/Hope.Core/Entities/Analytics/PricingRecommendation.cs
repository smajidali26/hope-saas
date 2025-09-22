using Hope.Core.Common;

namespace Hope.Core.Entities.Analytics;

/// <summary>
/// AI pricing recommendation entity for dynamic pricing
/// </summary>
public class PricingRecommendation : AuditableEntity
{
    public Guid RoomTypeId { get; set; }
    public DateTime Date { get; set; }
    public decimal RecommendedPrice { get; set; }
    public decimal CurrentPrice { get; set; }
    public decimal PriceChangePercentage { get; set; }
    public string Reasoning { get; set; } = string.Empty; // AI reasoning for price change
    public decimal ExpectedRevenueLift { get; set; }
    public bool IsApplied { get; set; }
    
    // Navigation properties
    public RoomType RoomType { get; set; } = null!;
}