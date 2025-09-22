using Hope.Core.Common;

namespace Hope.Core.Entities.Analytics;

/// <summary>
/// Service quality metrics entity for tracking service performance
/// </summary>
public class ServiceQualityMetrics : AuditableEntity
{
    public Guid HotelId { get; set; }
    public DateTime Date { get; set; }
    public decimal AverageRating { get; set; }
    public decimal RoomServiceRating { get; set; }
    public decimal HousekeepingRating { get; set; }
    public decimal FrontDeskRating { get; set; }
    public int TotalFeedbacks { get; set; }
    public int PositiveFeedbacks { get; set; }
    public int NegativeFeedbacks { get; set; }
    public string TopComplaints { get; set; } = string.Empty; // JSON
    public string TopPraises { get; set; } = string.Empty; // JSON
    
    // Navigation properties
    public Hotel Hotel { get; set; } = null!;
}