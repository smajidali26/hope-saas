using Hope.Core.Common;
using Hope.Core.Entities;

namespace Hope.Core.Entities.Analytics;

/// <summary>
/// Smart alert entity for AI-powered notifications
/// </summary>
public class SmartAlert : AuditableEntity
{
    public Guid HotelId { get; set; }
    public AlertType Type { get; set; }
    public AlertSeverity Severity { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string ActionRequired { get; set; } = string.Empty;
    public bool IsResolved { get; set; }
    public DateTime? ResolvedAt { get; set; }
    public string RelatedEntityId { get; set; } = string.Empty; // Can reference any entity
    public string RelatedEntityType { get; set; } = string.Empty;
    
    // Navigation properties
    public Hotel Hotel { get; set; } = null!;
}