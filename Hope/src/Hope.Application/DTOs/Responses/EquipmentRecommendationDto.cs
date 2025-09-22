namespace Hope.Application.DTOs.Responses;

/// <summary>
/// Response DTO for equipment recommendations
/// </summary>
public class EquipmentRecommendationDto
{
    public string EquipmentName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int RecommendedQuantity { get; set; }
    public bool IsEssential { get; set; }
    public decimal EstimatedCost { get; set; }
    public string Justification { get; set; } = string.Empty;
}