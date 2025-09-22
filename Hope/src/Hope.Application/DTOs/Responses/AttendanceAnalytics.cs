namespace Hope.Application.DTOs.Responses;

/// <summary>
/// Response DTO for attendance analytics
/// </summary>
public class AttendanceAnalytics
{
    public DateTime Date { get; set; }
    public int ExpectedAttendees { get; set; }
    public int ActualAttendees { get; set; }
    public decimal AttendanceRate { get; set; }
    public int NoShowCount { get; set; }
    public decimal NoShowRate { get; set; }
}