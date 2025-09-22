using Hope.Core.Common;

namespace Hope.Core.Entities.Analytics;

/// <summary>
/// Guest analytics entity for AI-driven guest behavior analysis
/// </summary>
public class GuestAnalytics : AuditableEntity
{
    public Guid GuestId { get; set; }
    public int TotalStays { get; set; }
    public decimal TotalSpent { get; set; }
    public decimal AverageStayDuration { get; set; }
    public string PreferredRoomType { get; set; } = string.Empty;
    public string PreferredServices { get; set; } = string.Empty; // JSON
    public decimal SatisfactionScore { get; set; }
    public string BehaviorPattern { get; set; } = string.Empty; // JSON
    public DateTime LastAnalyzed { get; set; }
    
    // Navigation properties
    public Guest Guest { get; set; } = null!;
}