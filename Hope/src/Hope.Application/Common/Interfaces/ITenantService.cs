using Hope.Core.Common;

namespace Hope.Application.Common.Interfaces;

/// <summary>
/// Generic service interface for tenant-aware aggregate root entities
/// </summary>
/// <typeparam name="T">Entity type that implements IAggregateRoot and inherits from TenantAuditableEntity</typeparam>
public interface ITenantService<T> : ITenantEntityService<T> where T : TenantAuditableEntity, IAggregateRoot
{
    // Inherits all methods from ITenantEntityService<T>
    // Additional methods specific to tenant-aware aggregate roots can be added here
}