using Hope.Core.Common;

namespace Hope.Core.Entities.Analytics;

/// <summary>
/// Occupancy analytics entity for tracking room occupancy metrics
/// </summary>
public class OccupancyAnalytics : AuditableEntity
{
    public Guid HotelId { get; set; }
    public DateTime Date { get; set; }
    public int TotalRooms { get; set; }
    public int OccupiedRooms { get; set; }
    public int AvailableRooms { get; set; }
    public int OutOfOrderRooms { get; set; }
    public decimal OccupancyRate { get; set; }
    public TimeSpan AverageStayDuration { get; set; }
    
    // Navigation properties
    public Hotel Hotel { get; set; } = null!;
}