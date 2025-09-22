using Hope.Application.Common.Interfaces.Core;
using Hope.Core.Entities;
using Hope.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hope.Infrastructure.Services.Core;

/// <summary>
/// Reservation service implementation for booking management
/// </summary>
public class ReservationService : BaseAggregateService<Reservation>, IReservationService
{
    private readonly ILogger<ReservationService> _logger;

    public ReservationService(HopeDbContext context, ILogger<ReservationService> logger) : base(context)
    {
        _logger = logger;
    }

    public override async Task<Reservation?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Reservations
            .Include(r => r.Guest)
            .Include(r => r.Room)
                .ThenInclude(r => r.Hotel)
            .Include(r => r.Payments)
            .Include(r => r.ServiceOrders)
                .ThenInclude(so => so.Service)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Reservation>> GetByGuestIdAsync(Guid guestId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(guestId.ToString(), nameof(guestId));

        return await _context.Reservations
            .Include(r => r.Room)
                .ThenInclude(r => r.Hotel)
            .Where(r => r.GuestId == guestId)
            .OrderByDescending(r => r.CheckInDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Reservation>> GetByRoomIdAsync(Guid roomId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(roomId.ToString(), nameof(roomId));

        return await _context.Reservations
            .Include(r => r.Guest)
            .Where(r => r.RoomId == roomId)
            .OrderByDescending(r => r.CheckInDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Reservation>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
    {
        if (startDate > endDate)
            throw new ArgumentException("Start date must be before end date");

        return await _context.Reservations
            .Include(r => r.Guest)
            .Include(r => r.Room)
                .ThenInclude(r => r.Hotel)
            .Where(r => r.CheckInDate <= endDate && r.CheckOutDate >= startDate)
            .OrderBy(r => r.CheckInDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Reservation>> GetByStatusAsync(ReservationStatus status, CancellationToken cancellationToken = default)
    {
        return await _context.Reservations
            .Include(r => r.Guest)
            .Include(r => r.Room)
                .ThenInclude(r => r.Hotel)
            .Where(r => r.Status == status)
            .OrderByDescending(r => r.CheckInDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<Reservation> CheckInAsync(Guid reservationId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(reservationId.ToString(), nameof(reservationId));

        var reservation = await GetByIdAsync(reservationId, cancellationToken);
        if (reservation == null)
            throw new InvalidOperationException($"Reservation {reservationId} not found");

        if (reservation.Status != ReservationStatus.Confirmed)
            throw new InvalidOperationException($"Reservation {reservationId} is not in confirmed status");

        reservation.Status = ReservationStatus.CheckedIn;
        reservation.ActualCheckInTime = DateTime.UtcNow;

        var result = await UpdateAsync(reservation, cancellationToken);

        _logger.LogInformation("Checked in reservation {ReservationId} for guest {GuestId}", 
            reservationId, reservation.GuestId);

        return result;
    }

    public async Task<Reservation> CheckOutAsync(Guid reservationId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(reservationId.ToString(), nameof(reservationId));

        var reservation = await GetByIdAsync(reservationId, cancellationToken);
        if (reservation == null)
            throw new InvalidOperationException($"Reservation {reservationId} not found");

        if (reservation.Status != ReservationStatus.CheckedIn)
            throw new InvalidOperationException($"Reservation {reservationId} is not checked in");

        reservation.Status = ReservationStatus.CheckedOut;
        reservation.ActualCheckOutTime = DateTime.UtcNow;

        var result = await UpdateAsync(reservation, cancellationToken);

        _logger.LogInformation("Checked out reservation {ReservationId} for guest {GuestId}", 
            reservationId, reservation.GuestId);

        return result;
    }

    public async Task<bool> IsRoomAvailableAsync(Guid roomId, DateTime checkIn, DateTime checkOut, Guid? excludeReservationId = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(roomId.ToString(), nameof(roomId));

        if (checkIn >= checkOut)
            throw new ArgumentException("Check-in date must be before check-out date");

        var query = _context.Reservations
            .Where(r => r.RoomId == roomId && 
                       r.Status != ReservationStatus.Cancelled &&
                       r.Status != ReservationStatus.NoShow &&
                       r.CheckInDate < checkOut && 
                       r.CheckOutDate > checkIn);

        if (excludeReservationId.HasValue)
            query = query.Where(r => r.Id != excludeReservationId.Value);

        return !await query.AnyAsync(cancellationToken);
    }

    public async Task<IEnumerable<Room>> GetAvailableRoomsAsync(DateTime checkIn, DateTime checkOut, int? capacity = null, CancellationToken cancellationToken = default)
    {
        if (checkIn >= checkOut)
            throw new ArgumentException("Check-in date must be before check-out date");

        var occupiedRoomIds = await _context.Reservations
            .Where(r => r.Status != ReservationStatus.Cancelled &&
                       r.Status != ReservationStatus.NoShow &&
                       r.CheckInDate < checkOut && 
                       r.CheckOutDate > checkIn)
            .Select(r => r.RoomId)
            .Distinct()
            .ToListAsync(cancellationToken);

        var query = _context.Rooms
            .Include(r => r.RoomType)
            .Include(r => r.Hotel)
            .Where(r => r.Status == RoomStatus.Available && 
                       !occupiedRoomIds.Contains(r.Id));

        if (capacity.HasValue)
            query = query.Where(r => r.RoomType.Capacity >= capacity.Value);

        return await query
            .OrderBy(r => r.RoomNumber)
            .ToListAsync(cancellationToken);
    }

    public override async Task<Reservation> CreateAsync(Reservation reservation, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(reservation);

        // Validate room availability
        if (!await IsRoomAvailableAsync(reservation.RoomId, reservation.CheckInDate, reservation.CheckOutDate, cancellationToken: cancellationToken))
        {
            throw new InvalidOperationException($"Room {reservation.RoomId} is not available for the selected dates");
        }

        var result = await base.CreateAsync(reservation, cancellationToken);

        _logger.LogInformation("Created reservation {ReservationId} for guest {GuestId} and room {RoomId}", 
            reservation.Id, reservation.GuestId, reservation.RoomId);

        return result;
    }
}