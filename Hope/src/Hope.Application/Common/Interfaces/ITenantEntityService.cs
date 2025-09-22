using Hope.Core.Common;

namespace Hope.Application.Common.Interfaces;

/// <summary>
/// Generic service interface for tenant-aware entities
/// </summary>
/// <typeparam name="T">Entity type that inherits from TenantAuditableEntity</typeparam>
public interface ITenantEntityService<T> where T : TenantAuditableEntity
{
    Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<T> CreateAsync(T entity, CancellationToken cancellationToken = default);
    Task<T> UpdateAsync(T entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<T>> GetByOrganizationIdAsync(Guid organizationId, CancellationToken cancellationToken = default);
    Task<int> GetCountByOrganizationIdAsync(Guid organizationId, CancellationToken cancellationToken = default);
}