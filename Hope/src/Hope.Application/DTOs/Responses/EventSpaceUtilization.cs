namespace Hope.Application.DTOs.Responses;

/// <summary>
/// Response DTO for event space utilization analytics
/// </summary>
public class EventSpaceUtilization
{
    public Guid EventSpaceId { get; set; }
    public string EventSpaceName { get; set; } = string.Empty;
    public decimal UtilizationRate { get; set; }
    public int TotalBookedHours { get; set; }
    public int TotalAvailableHours { get; set; }
    public decimal Revenue { get; set; }
    public decimal RevenuePerHour { get; set; }
}