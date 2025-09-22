namespace Hope.Application.DTOs.Responses;

/// <summary>
/// Response DTO for event metrics analytics
/// </summary>
public class EventMetrics
{
    public int TotalEvents { get; set; }
    public int CompletedEvents { get; set; }
    public int CancelledEvents { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal AverageEventRevenue { get; set; }
    public int TotalAttendees { get; set; }
    public decimal AverageAttendeesPerEvent { get; set; }
    public decimal SpaceUtilizationRate { get; set; }
    public decimal CancellationRate { get; set; }
}