using Hope.Application.Common.Interfaces.Core;
using Hope.Core.Entities;
using Hope.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hope.Infrastructure.Services.Core;

public class RoomTypeService : BaseService<RoomType>, IRoomTypeService
{
    private readonly ILogger<RoomTypeService> _logger;

    public RoomTypeService(HopeDbContext context, ILogger<RoomTypeService> logger) 
        : base(context)
    {
        _logger = logger;
    }

    public async Task<RoomType?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(rt => rt.Rooms)
            .FirstOrDefaultAsync(rt => rt.Name == name, cancellationToken);
    }

    public async Task<IEnumerable<RoomType>> GetByCapacityAsync(int capacity, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(rt => rt.Capacity == capacity)
            .OrderBy(rt => rt.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<RoomType>> GetByPriceRangeAsync(decimal minPrice, decimal maxPrice, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(rt => rt.BasePrice >= minPrice && rt.BasePrice <= maxPrice)
            .OrderBy(rt => rt.BasePrice)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> IsNameUniqueAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var query = _dbSet.Where(rt => rt.Name == name);
        if (excludeId.HasValue)
            query = query.Where(rt => rt.Id != excludeId.Value);
        
        return !await query.AnyAsync(cancellationToken);
    }
}