namespace Hope.Application.DTOs.Responses;

/// <summary>
/// Response DTO for event trend analytics
/// </summary>
public class EventTrend
{
    public DateTime Month { get; set; }
    public int EventCount { get; set; }
    public decimal Revenue { get; set; }
    public int AttendeeCount { get; set; }
    public decimal GrowthRate { get; set; }
}