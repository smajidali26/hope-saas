using Hope.Core.Entities.Events;
using Hope.Core.Entities;
using Hope.Application.DTOs.Requests;
using Hope.Application.DTOs.Responses;

namespace Hope.Application.Common.Interfaces.Events;

/// <summary>
/// Application service interface for EventAttendee management
/// </summary>
public interface IEventAttendeeService
{
    Task<EventAttendee?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<EventAttendee>> GetByEventAsync(Guid eventId, CancellationToken cancellationToken = default);
    Task<IEnumerable<EventAttendee>> GetByStatusAsync(Guid eventId, AttendeeStatus status, CancellationToken cancellationToken = default);
    Task<EventAttendee?> GetByEmailAsync(Guid eventId, string email, CancellationToken cancellationToken = default);
    Task<EventAttendee> CreateAsync(EventAttendee attendee, CancellationToken cancellationToken = default);
    Task<EventAttendee> UpdateAsync(EventAttendee attendee, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<EventAttendee> InviteAsync(Guid attendeeId, CancellationToken cancellationToken = default);
    Task<EventAttendee> ConfirmAsync(Guid attendeeId, CancellationToken cancellationToken = default);
    Task<EventAttendee> CheckInAsync(Guid attendeeId, CancellationToken cancellationToken = default);
    Task<EventAttendee> CheckOutAsync(Guid attendeeId, CancellationToken cancellationToken = default);
    Task<EventAttendee> CancelAsync(Guid attendeeId, CancellationToken cancellationToken = default);
    Task<EventAttendee> MarkAsNoShowAsync(Guid attendeeId, CancellationToken cancellationToken = default);
    Task<BulkInvitationResultDto> BulkInviteAsync(BulkInvitationRequestDto request, CancellationToken cancellationToken = default);
    Task<SeatingArrangementDto> OptimizeSeatingAsync(SeatingOptimizationRequestDto request, CancellationToken cancellationToken = default);
    Task<EventAttendee> AssignSeatingAsync(Guid attendeeId, int? tableNumber, int? seatNumber, CancellationToken cancellationToken = default);
    Task<string> GenerateQrCodeAsync(Guid attendeeId, CancellationToken cancellationToken = default);
    Task<int> GetAttendeeCountAsync(Guid eventId, AttendeeStatus? status = null, CancellationToken cancellationToken = default);
    Task<IEnumerable<EventAttendee>> SearchAttendeesAsync(Guid eventId, string searchTerm, CancellationToken cancellationToken = default);
    Task<NameBadgeDto> GenerateNameBadgeAsync(Guid attendeeId, CancellationToken cancellationToken = default);
    Task<AccommodationValidationResultDto> ValidateAccommodationsAsync(Guid attendeeId, CancellationToken cancellationToken = default);
}