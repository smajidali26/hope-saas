using Hope.Application.Common.Interfaces.Core;
using Hope.Core.Entities;
using Hope.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hope.Infrastructure.Services.Core;

public class StaffService : BaseService<Staff>, IStaffService
{
    private readonly ILogger<StaffService> _logger;

    public StaffService(HopeDbContext context, ILogger<StaffService> logger) : base(context)
    {
        _logger = logger;
    }

    public async Task<IEnumerable<Staff>> GetByHotelIdAsync(Guid hotelId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(s => s.Department)
            .Where(s => s.HotelId == hotelId)
            .OrderBy(s => s.LastName)
            .ThenBy(s => s.FirstName)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Staff>> GetByDepartmentIdAsync(Guid departmentId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(s => s.Department)
            .Where(s => s.DepartmentId == departmentId)
            .OrderBy(s => s.LastName)
            .ThenBy(s => s.FirstName)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Staff>> GetByRoleAsync(StaffRole role, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(s => s.Department)
            .Where(s => s.Role == role)
            .OrderBy(s => s.LastName)
            .ThenBy(s => s.FirstName)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Staff>> GetActiveStaffAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(s => s.Department)
            .Where(s => s.IsActive)
            .OrderBy(s => s.LastName)
            .ThenBy(s => s.FirstName)
            .ToListAsync(cancellationToken);
    }

    public async Task<Staff?> GetByEmployeeNumberAsync(string employeeNumber, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(s => s.Department)
            .Include(s => s.Hotel)
            .FirstOrDefaultAsync(s => s.EmployeeNumber == employeeNumber, cancellationToken);
    }
}