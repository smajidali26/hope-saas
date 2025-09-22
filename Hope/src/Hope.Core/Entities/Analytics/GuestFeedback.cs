using Hope.Core.Common;

namespace Hope.Core.Entities.Analytics;

/// <summary>
/// Guest feedback entity for customer satisfaction tracking
/// </summary>
public class GuestFeedback : AuditableEntity
{
    public Guid ReservationId { get; set; }
    public int OverallRating { get; set; } // 1-5 stars
    public int RoomRating { get; set; }
    public int ServiceRating { get; set; }
    public int StaffRating { get; set; }
    public int CleanlinessRating { get; set; }
    public string Comments { get; set; } = string.Empty;
    public string PositiveAspects { get; set; } = string.Empty; // AI-extracted
    public string NegativeAspects { get; set; } = string.Empty; // AI-extracted
    public FeedbackSentiment Sentiment { get; set; }
    public DateTime SubmittedAt { get; set; }
    
    // Navigation properties
    public Reservation Reservation { get; set; } = null!;
}