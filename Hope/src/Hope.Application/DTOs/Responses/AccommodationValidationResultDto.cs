namespace Hope.Application.DTOs.Responses;

/// <summary>
/// Response DTO for accommodation validation results
/// </summary>
public class AccommodationValidationResultDto
{
    public bool CanAccommodate { get; set; }
    public List<string> AccommodatedNeeds { get; set; } = new();
    public List<string> UnmetNeeds { get; set; } = new();
    public decimal AdditionalCost { get; set; }
    public List<string> Recommendations { get; set; } = new();
}