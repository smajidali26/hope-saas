namespace Hope.Application.DTOs.Responses;

/// <summary>
/// Response DTO for event space layout recommendations
/// </summary>
public class EventSpaceLayoutRecommendationDto
{
    public string LayoutType { get; set; } = string.Empty;
    public int RecommendedCapacity { get; set; }
    public Dictionary<string, object> LayoutConfiguration { get; set; } = new();
    public List<string> RequiredEquipment { get; set; } = new();
    public decimal AdditionalCost { get; set; }
}