using Hope.Core.Common;

namespace Hope.Core.Entities.SaaS;

/// <summary>
/// User entity for authentication and authorization
/// </summary>
public class User : AuditableEntity, IAggregateRoot
{
    private readonly List<IDomainEvent> _domainEvents = new();
    
    public Guid OrganizationId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public UserStatus Status { get; set; } = UserStatus.Active;
    public bool EmailConfirmed { get; set; } = false;
    public string? EmailConfirmationToken { get; set; }
    public string? PasswordResetToken { get; set; }
    public DateTime? PasswordResetTokenExpires { get; set; }
    public DateTime? LastLoginAt { get; set; }
    public int LoginAttempts { get; set; } = 0;
    public DateTime? LockedOutUntil { get; set; }
    public bool TwoFactorEnabled { get; set; } = false;
    public string? TwoFactorSecret { get; set; }
    public string TimeZone { get; set; } = "UTC";
    public string Language { get; set; } = "en-US";
    public string? Avatar { get; set; }
    public string? Preferences { get; set; }
    public DateTime PasswordChangedAt { get; set; } = DateTime.UtcNow;
    
    // Compatibility properties for legacy code
    public string? ProfilePictureUrl 
    { 
        get => Avatar; 
        set => Avatar = value; 
    }
    
    public DateTime? PasswordResetTokenExpiry 
    { 
        get => PasswordResetTokenExpires; 
        set => PasswordResetTokenExpires = value; 
    }
    
    // Navigation properties
    public Organization Organization { get; set; } = null!;
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public ICollection<UserPermission> UserPermissions { get; set; } = new List<UserPermission>();
    public ICollection<UserSession> UserSessions { get; set; } = new List<UserSession>();

    // IAggregateRoot implementation
    public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();
    
    public void AddDomainEvent(IDomainEvent eventItem)
    {
        _domainEvents.Add(eventItem);
    }
    
    public void RemoveDomainEvent(IDomainEvent eventItem)
    {
        _domainEvents.Remove(eventItem);
    }
    
    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }
}