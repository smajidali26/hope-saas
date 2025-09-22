using Hope.Core.Common;

namespace Hope.Core.Entities;

/// <summary>
/// Guest preference entity for storing personalized preferences
/// </summary>
public class GuestPreference : AuditableEntity
{
    public Guid GuestId { get; set; }
    public string PreferenceType { get; set; } = string.Empty; // Room, Service, Dietary, etc.
    public string PreferenceValue { get; set; } = string.Empty;
    
    // Navigation properties
    public Guest Guest { get; set; } = null!;
}