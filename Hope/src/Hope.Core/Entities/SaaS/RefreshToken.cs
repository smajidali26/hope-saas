using Hope.Core.Common;

namespace Hope.Core.Entities.SaaS;

/// <summary>
/// Refresh token entity for JWT token refresh functionality
/// </summary>
public class RefreshToken : AuditableEntity
{
    public Guid UserId { get; set; }
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public bool IsRevoked { get; set; }
    public string? RevokedReason { get; set; }
    public DateTime? RevokedAt { get; set; }
    public Guid? RevokedByUserId { get; set; }
    public string? ReplacedByToken { get; set; }
    public string IpAddress { get; set; } = string.Empty;
    public string UserAgent { get; set; } = string.Empty;

    // Navigation properties
    public User User { get; set; } = null!;
    public User? RevokedByUser { get; set; }

    // Computed properties
    public bool IsExpired => DateTime.UtcNow >= ExpiresAt;
    public bool IsActive => !IsRevoked && !IsExpired;

    // Methods
    public void Revoke(string reason, Guid? revokedByUserId = null, string? replacedByToken = null)
    {
        IsRevoked = true;
        RevokedReason = reason;
        RevokedAt = DateTime.UtcNow;
        RevokedByUserId = revokedByUserId;
        ReplacedByToken = replacedByToken;
    }
}