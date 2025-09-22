using Hope.Application.Common.Interfaces;
using Hope.Application.Common.Interfaces.Core;
using Hope.Core.Entities;
using Hope.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hope.Infrastructure.Services.Core;

public class RoomService : BaseAggregateService<Room>, IRoomService
{
    private readonly ILogger<RoomService> _logger;

    public RoomService(HopeDbContext context, ILogger<RoomService> logger) 
        : base(context)
    {
        _logger = logger;
    }

    public async Task<Room?> GetByRoomNumberAsync(string roomNumber, Guid hotelId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(r => r.Hotel)
            .Include(r => r.RoomType)
            .FirstOrDefaultAsync(r => r.RoomNumber == roomNumber && r.HotelId == hotelId, cancellationToken);
    }

    public async Task<IEnumerable<Room>> GetByHotelIdAsync(Guid hotelId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(r => r.RoomType)
            .Where(r => r.HotelId == hotelId)
            .OrderBy(r => r.Floor)
            .ThenBy(r => r.RoomNumber)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Room>> GetByRoomTypeAsync(Guid roomTypeId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(r => r.Hotel)
            .Include(r => r.RoomType)
            .Where(r => r.RoomTypeId == roomTypeId)
            .OrderBy(r => r.Hotel.Name)
            .ThenBy(r => r.RoomNumber)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Room>> GetByStatusAsync(RoomStatus status, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(r => r.Hotel)
            .Include(r => r.RoomType)
            .Where(r => r.Status == status)
            .OrderBy(r => r.Hotel.Name)
            .ThenBy(r => r.RoomNumber)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Room>> GetByFloorAsync(int floor, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(r => r.Hotel)
            .Include(r => r.RoomType)
            .Where(r => r.Floor == floor)
            .OrderBy(r => r.RoomNumber)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Room>> GetAvailableRoomsAsync(Guid hotelId, DateTime checkIn, DateTime checkOut, CancellationToken cancellationToken = default)
    {
        var occupiedRoomIds = await _context.Reservations
            .Where(r => r.Room.HotelId == hotelId &&
                       r.CheckInDate < checkOut &&
                       r.CheckOutDate > checkIn &&
                       r.Status != ReservationStatus.Cancelled)
            .Select(r => r.RoomId)
            .ToListAsync(cancellationToken);

        return await _dbSet
            .Include(r => r.RoomType)
            .Where(r => r.HotelId == hotelId &&
                       r.Status == RoomStatus.Available &&
                       !occupiedRoomIds.Contains(r.Id))
            .OrderBy(r => r.Floor)
            .ThenBy(r => r.RoomNumber)
            .ToListAsync(cancellationToken);
    }

    public async Task<Room> UpdateStatusAsync(Guid roomId, RoomStatus status, CancellationToken cancellationToken = default)
    {
        var room = await GetByIdAsync(roomId, cancellationToken);
        if (room == null)
            throw new InvalidOperationException($"Room with ID {roomId} not found");

        room.Status = status;
        return await UpdateAsync(room, cancellationToken);
    }

    public async Task<bool> IsRoomNumberUniqueAsync(string roomNumber, Guid hotelId, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var query = _dbSet.Where(r => r.RoomNumber == roomNumber && r.HotelId == hotelId);
        if (excludeId.HasValue)
            query = query.Where(r => r.Id != excludeId.Value);
        
        return !await query.AnyAsync(cancellationToken);
    }
}