using Hope.Core.Common;

namespace Hope.Core.Entities.Analytics;

/// <summary>
/// Operational metrics entity for tracking hotel operational efficiency
/// </summary>
public class OperationalMetrics : AuditableEntity
{
    public Guid HotelId { get; set; }
    public DateTime Date { get; set; }
    public TimeSpan AverageCheckInTime { get; set; }
    public TimeSpan AverageCheckOutTime { get; set; }
    public TimeSpan AverageRoomCleaningTime { get; set; }
    public int MaintenanceRequestsCount { get; set; }
    public TimeSpan AverageMaintenanceResponseTime { get; set; }
    public decimal StaffEfficiencyScore { get; set; }
    public int GuestComplaintsCount { get; set; }
    public TimeSpan AverageComplaintResolutionTime { get; set; }
    
    // Navigation properties
    public Hotel Hotel { get; set; } = null!;
}