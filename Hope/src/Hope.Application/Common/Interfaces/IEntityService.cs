using Hope.Core.Common;

namespace Hope.Application.Common.Interfaces;

/// <summary>
/// Generic service interface for auditable entities
/// </summary>
/// <typeparam name="T">Entity type that inherits from AuditableEntity</typeparam>
public interface IEntityService<T> where T : AuditableEntity
{
    Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<T> CreateAsync(T entity, CancellationToken cancellationToken = default);
    Task<T> UpdateAsync(T entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}