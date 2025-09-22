namespace Hope.Application.DTOs.Responses;

/// <summary>
/// Response DTO for event scheduling validation results
/// </summary>
public class EventSchedulingResultDto
{
    public bool IsAvailable { get; set; }
    public List<string> Conflicts { get; set; } = new();
    public List<string> Warnings { get; set; } = new();
    public DateTime? SuggestedAlternativeStart { get; set; }
    public DateTime? SuggestedAlternativeEnd { get; set; }
}