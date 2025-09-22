using Hope.Core.Entities.SaaS;

namespace Hope.Application.Common.Interfaces.SaaS;

/// <summary>
/// Organization service interface for SaaS tenant management
/// </summary>
public interface IOrganizationService
{
    Task<Organization?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Organization?> GetByNameAsync(string name, CancellationToken cancellationToken = default);
    Task<IEnumerable<Organization>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Organization>> GetActiveOrganizationsAsync(CancellationToken cancellationToken = default);
    Task<Organization> CreateAsync(Organization organization, CancellationToken cancellationToken = default);
    Task<Organization> CreateWithDefaultsAsync(Organization organization, CancellationToken cancellationToken = default);
    Task<Organization> UpdateAsync(Organization organization, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> IsNameUniqueAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default);
    Task<bool> IsTrialActiveAsync(Guid organizationId, CancellationToken cancellationToken = default);
}