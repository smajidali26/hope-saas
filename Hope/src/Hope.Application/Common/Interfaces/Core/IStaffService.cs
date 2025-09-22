using Hope.Core.Entities;

namespace Hope.Application.Common.Interfaces.Core;

/// <summary>
/// Staff service interface for hotel staff management
/// </summary>
public interface IStaffService : IEntityService<Staff>
{
    Task<IEnumerable<Staff>> GetByHotelIdAsync(Guid hotelId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Staff>> GetByDepartmentIdAsync(Guid departmentId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Staff>> GetByRoleAsync(StaffRole role, CancellationToken cancellationToken = default);
    Task<IEnumerable<Staff>> GetActiveStaffAsync(CancellationToken cancellationToken = default);
    Task<Staff?> GetByEmployeeNumberAsync(string employeeNumber, CancellationToken cancellationToken = default);
}