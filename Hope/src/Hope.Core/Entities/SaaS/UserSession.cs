using Hope.Core.Common;

namespace Hope.Core.Entities.SaaS;

/// <summary>
/// User session entity for tracking user login sessions and activity
/// </summary>
public class UserSession : AuditableEntity
{
    public Guid UserId { get; set; }
    public string SessionToken { get; set; } = string.Empty;
    public string IpAddress { get; set; } = string.Empty;
    public string UserAgent { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public DateTime? LastActivityAt { get; set; }
    public bool IsActive { get; set; } = true;
    
    // Navigation properties
    public User User { get; set; } = null!;
}