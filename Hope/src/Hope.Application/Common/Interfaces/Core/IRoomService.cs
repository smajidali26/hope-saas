using Hope.Core.Entities;

namespace Hope.Application.Common.Interfaces.Core;

/// <summary>
/// Room service interface for room management operations
/// </summary>
public interface IRoomService : IService<Room>
{
    Task<Room?> GetByRoomNumberAsync(string roomNumber, Guid hotelId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Room>> GetByHotelIdAsync(Guid hotelId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Room>> GetByRoomTypeAsync(Guid roomTypeId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Room>> GetByStatusAsync(RoomStatus status, CancellationToken cancellationToken = default);
    Task<IEnumerable<Room>> GetByFloorAsync(int floor, CancellationToken cancellationToken = default);
    Task<IEnumerable<Room>> GetAvailableRoomsAsync(Guid hotelId, DateTime checkIn, DateTime checkOut, CancellationToken cancellationToken = default);
    Task<Room> UpdateStatusAsync(Guid roomId, RoomStatus status, CancellationToken cancellationToken = default);
    Task<bool> IsRoomNumberUniqueAsync(string roomNumber, Guid hotelId, Guid? excludeId = null, CancellationToken cancellationToken = default);
}