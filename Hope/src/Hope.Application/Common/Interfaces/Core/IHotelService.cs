using Hope.Core.Entities;

namespace Hope.Application.Common.Interfaces.Core;

/// <summary>
/// Hotel service interface for hotel-specific operations
/// </summary>
public interface IHotelService : ITenantService<Hotel>
{
    Task<Hotel?> GetByNameAsync(string name, CancellationToken cancellationToken = default);
    Task<IEnumerable<Hotel>> GetByStarRatingAsync(int starRating, CancellationToken cancellationToken = default);
    Task<IEnumerable<Hotel>> GetByCityAsync(string city, CancellationToken cancellationToken = default);
    Task<IEnumerable<Hotel>> GetByCountryAsync(string country, CancellationToken cancellationToken = default);
    Task<bool> IsNameUniqueAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default);
    Task<int> GetTotalRoomsAsync(Guid hotelId, CancellationToken cancellationToken = default);
    Task<decimal> GetOccupancyRateAsync(Guid hotelId, DateTime date, CancellationToken cancellationToken = default);
}