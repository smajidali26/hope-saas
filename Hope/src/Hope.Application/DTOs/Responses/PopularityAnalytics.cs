using Hope.Core.Entities;

namespace Hope.Application.DTOs.Responses;

/// <summary>
/// Response DTO for popularity analytics
/// </summary>
public class PopularityAnalytics
{
    public EventType EventType { get; set; }
    public int EventCount { get; set; }
    public decimal Revenue { get; set; }
    public int TotalAttendees { get; set; }
    public decimal AverageAttendees { get; set; }
    public decimal PopularityScore { get; set; }
}