namespace Hope.Application.DTOs.Responses;

/// <summary>
/// Response DTO for event revenue analytics
/// </summary>
public class EventRevenueAnalytics
{
    public DateTime Date { get; set; }
    public decimal Revenue { get; set; }
    public int EventCount { get; set; }
    public decimal AverageRevenuePerEvent { get; set; }
}