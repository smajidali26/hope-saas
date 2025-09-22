using Hope.Core.Common;

namespace Hope.Core.Entities.Analytics;

/// <summary>
/// Revenue analytics entity for tracking revenue metrics
/// </summary>
public class RevenueAnalytics : AuditableEntity
{
    public Guid HotelId { get; set; }
    public DateTime Date { get; set; }
    public decimal RoomRevenue { get; set; }
    public decimal ServiceRevenue { get; set; }
    public decimal TotalRevenue { get; set; }
    public int OccupancyRate { get; set; }
    public decimal AverageRoomRate { get; set; }
    public decimal RevenuePAR { get; set; } // Revenue Per Available Room
    
    // Navigation properties
    public Hotel Hotel { get; set; } = null!;
}