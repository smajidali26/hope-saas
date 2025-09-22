using Hope.Application.Common.Interfaces;
using Hope.Application.Common.Interfaces.Core;
using Hope.Core.Entities;
using Hope.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hope.Infrastructure.Services.Core;

public class HotelService : BaseTenantAggregateService<Hotel>, IHotelService
{
    private readonly ILogger<HotelService> _logger;

    public HotelService(HopeDbContext context, ITenantContext tenantContext, ILogger<HotelService> logger) 
        : base(context, tenantContext)
    {
        _logger = logger;
    }

    public async Task<Hotel?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(h => h.Rooms)
            .Include(h => h.Staff)
            .Include(h => h.Services)
            .FirstOrDefaultAsync(h => h.Name == name, cancellationToken);
    }

    public async Task<IEnumerable<Hotel>> GetByStarRatingAsync(int starRating, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(h => h.StarRating == starRating)
            .OrderBy(h => h.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Hotel>> GetByCityAsync(string city, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(h => h.City == city)
            .OrderBy(h => h.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Hotel>> GetByCountryAsync(string country, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(h => h.Country == country)
            .OrderBy(h => h.City)
            .ThenBy(h => h.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> IsNameUniqueAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var query = _dbSet.Where(h => h.Name == name);
        if (excludeId.HasValue)
            query = query.Where(h => h.Id != excludeId.Value);
        
        return !await query.AnyAsync(cancellationToken);
    }

    public async Task<int> GetTotalRoomsAsync(Guid hotelId, CancellationToken cancellationToken = default)
    {
        return await _context.Rooms
            .CountAsync(r => r.HotelId == hotelId, cancellationToken);
    }

    public async Task<decimal> GetOccupancyRateAsync(Guid hotelId, DateTime date, CancellationToken cancellationToken = default)
    {
        var totalRooms = await GetTotalRoomsAsync(hotelId, cancellationToken);
        if (totalRooms == 0) return 0;

        var occupiedRooms = await _context.Reservations
            .CountAsync(r => r.Room.HotelId == hotelId &&
                           r.CheckInDate.Date <= date.Date &&
                           r.CheckOutDate.Date > date.Date &&
                           r.Status != ReservationStatus.Cancelled, cancellationToken);

        return (decimal)occupiedRooms / totalRooms * 100;
    }
}