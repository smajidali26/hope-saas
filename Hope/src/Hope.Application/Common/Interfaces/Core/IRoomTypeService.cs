using Hope.Core.Entities;

namespace Hope.Application.Common.Interfaces.Core;

/// <summary>
/// Room type service interface for room type operations
/// </summary>
public interface IRoomTypeService : IEntityService<RoomType>
{
    Task<RoomType?> GetByNameAsync(string name, CancellationToken cancellationToken = default);
    Task<IEnumerable<RoomType>> GetByCapacityAsync(int capacity, CancellationToken cancellationToken = default);
    Task<IEnumerable<RoomType>> GetByPriceRangeAsync(decimal minPrice, decimal maxPrice, CancellationToken cancellationToken = default);
    Task<bool> IsNameUniqueAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default);
}