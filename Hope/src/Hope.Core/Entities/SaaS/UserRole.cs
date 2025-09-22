using Hope.Core.Common;

namespace Hope.Core.Entities.SaaS;

/// <summary>
/// User-Role relationship entity for associating users with roles
/// </summary>
public class UserRole : AuditableEntity
{
    public Guid UserId { get; set; }
    public Guid RoleId { get; set; }
    public DateTime? ExpiresAt { get; set; }
    
    // Navigation properties
    public User User { get; set; } = null!;
    public Role Role { get; set; } = null!;
}

/// <summary>
/// Role-Permission relationship entity for associating roles with permissions
/// </summary>
public class RolePermission : AuditableEntity
{
    public Guid RoleId { get; set; }
    public Guid PermissionId { get; set; }
    
    // Navigation properties
    public Role Role { get; set; } = null!;
    public Permission Permission { get; set; } = null!;
}

/// <summary>
/// User-Permission relationship entity for direct user permissions (overrides or additional permissions)
/// </summary>
public class UserPermission : AuditableEntity
{
    public Guid UserId { get; set; }
    public Guid PermissionId { get; set; }
    public bool IsGranted { get; set; } = true;
    public DateTime? ExpiresAt { get; set; }
    
    // Navigation properties
    public User User { get; set; } = null!;
    public Permission Permission { get; set; } = null!;
}