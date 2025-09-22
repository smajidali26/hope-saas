namespace Hope.Core.Common;

public abstract class BaseEntity
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
    public Guid? UpdatedBy { get; set; }
}

/// <summary>
/// Tenant-aware base entity for multi-tenant data isolation
/// </summary>
public abstract class TenantAwareEntity : BaseEntity
{
    public Guid OrganizationId { get; set; }
}