namespace Hope.Core.Common;

/// <summary>
/// Auditable entity with soft delete functionality
/// </summary>
public abstract class AuditableEntity : BaseEntity
{
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public Guid? DeletedBy { get; set; }
}

/// <summary>
/// Tenant-aware auditable entity for multi-tenant data isolation
/// </summary>
public abstract class TenantAuditableEntity : AuditableEntity
{
    public Guid OrganizationId { get; set; }
}