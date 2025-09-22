using Hope.Core.Entities;

namespace Hope.Application.Common.Interfaces.Core;

/// <summary>
/// Department service interface for hotel department management
/// </summary>
public interface IDepartmentService : IEntityService<Department>
{
    Task<Department?> GetByNameAsync(string name, CancellationToken cancellationToken = default);
    Task<Department> AssignManagerAsync(Guid departmentId, Guid managerId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Staff>> GetDepartmentStaffAsync(Guid departmentId, CancellationToken cancellationToken = default);
    Task<bool> IsNameUniqueAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default);
}