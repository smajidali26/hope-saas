namespace Hope.Application.DTOs.Responses;

/// <summary>
/// Response DTO for customer satisfaction metrics
/// </summary>
public class CustomerSatisfactionMetrics
{
    public decimal AverageRating { get; set; }
    public int TotalReviews { get; set; }
    public Dictionary<int, int> RatingDistribution { get; set; } = new();
    public List<string> TopComplaints { get; set; } = new();
    public List<string> TopPraises { get; set; } = new();
}