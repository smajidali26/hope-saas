using Hope.Application.Common.Interfaces.Core;
using Hope.Core.Entities;
using Hope.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hope.Infrastructure.Services.Core;

public class DepartmentService : BaseService<Department>, IDepartmentService
{
    private readonly ILogger<DepartmentService> _logger;

    public DepartmentService(HopeDbContext context, ILogger<DepartmentService> logger) 
        : base(context)
    {
        _logger = logger;
    }

    public async Task<Department?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(d => d.Manager)
            .Include(d => d.Staff)
            .FirstOrDefaultAsync(d => d.Name == name, cancellationToken);
    }

    public async Task<Department> AssignManagerAsync(Guid departmentId, Guid managerId, CancellationToken cancellationToken = default)
    {
        var department = await GetByIdAsync(departmentId, cancellationToken);
        if (department == null)
            throw new InvalidOperationException($"Department with ID {departmentId} not found");

        department.ManagerId = managerId;
        return await UpdateAsync(department, cancellationToken);
    }

    public async Task<IEnumerable<Staff>> GetDepartmentStaffAsync(Guid departmentId, CancellationToken cancellationToken = default)
    {
        return await _context.Staff
            .Where(s => s.DepartmentId == departmentId)
            .OrderBy(s => s.LastName)
            .ThenBy(s => s.FirstName)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> IsNameUniqueAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var query = _dbSet.Where(d => d.Name == name);
        if (excludeId.HasValue)
            query = query.Where(d => d.Id != excludeId.Value);
        
        return !await query.AnyAsync(cancellationToken);
    }
}