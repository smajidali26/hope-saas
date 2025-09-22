namespace Hope.Application.DTOs.Responses;

/// <summary>
/// Response DTO for catering requirements
/// </summary>
public class CateringRequirementsDto
{
    public int TotalAttendees { get; set; }
    public Dictionary<string, int> DietaryRestrictions { get; set; } = new();
    public List<string> RecommendedMenuItems { get; set; } = new();
    public decimal EstimatedCost { get; set; }
    public List<string> SpecialRequirements { get; set; } = new();
}