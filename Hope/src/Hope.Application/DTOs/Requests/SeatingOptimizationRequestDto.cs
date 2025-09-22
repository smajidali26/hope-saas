namespace Hope.Application.DTOs.Requests;

/// <summary>
/// Request DTO for seating optimization
/// </summary>
public class SeatingOptimizationRequestDto
{
    public Guid EventId { get; set; }
    public Dictionary<string, string> AttendeePreferences { get; set; } = new();
    public List<string> SpecialRequirements { get; set; } = new();
}