using Hope.Core.Common;

namespace Hope.Core.Entities.Analytics;

/// <summary>
/// AI demand prediction entity for forecasting hotel demand
/// </summary>
public class DemandPrediction : AuditableEntity
{
    public Guid HotelId { get; set; }
    public DateTime PredictionDate { get; set; }
    public DateTime TargetDate { get; set; }
    public int PredictedOccupancy { get; set; }
    public decimal PredictedRevenue { get; set; }
    public decimal Confidence { get; set; }
    public string Factors { get; set; } = string.Empty; // JSON of factors affecting prediction
    
    // Navigation properties
    public Hotel Hotel { get; set; } = null!;
}