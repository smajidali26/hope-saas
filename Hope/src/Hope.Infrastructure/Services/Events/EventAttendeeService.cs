using Hope.Application.Common.Interfaces;
using Hope.Application.Common.Interfaces.Events;
using Hope.Application.Common.Interfaces.Domain;
using Hope.Application.DTOs.Requests;
using Hope.Application.DTOs.Responses;
using Hope.Core.Entities.Events;
using Hope.Core.Entities;
using Hope.Infrastructure.Data;
using Hope.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hope.Infrastructure.Services.Events;

/// <summary>
/// Implementation of EventAttendee service
/// </summary>
public class EventAttendeeService : BaseService<EventAttendee>, IEventAttendeeService
{
    private readonly ILogger<EventAttendeeService> _logger;
    private readonly IAttendeeManagementService _attendeeManagementService;

    public EventAttendeeService(
        HopeDbContext context,
        ILogger<EventAttendeeService> logger,
        IAttendeeManagementService attendeeManagementService) 
        : base(context)
    {
        _logger = logger;
        _attendeeManagementService = attendeeManagementService;
    }

    public async Task<IEnumerable<EventAttendee>> GetByEventAsync(Guid eventId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(ea => ea.EventId == eventId)
            .OrderBy(ea => ea.LastName)
            .ThenBy(ea => ea.FirstName)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<EventAttendee>> GetByStatusAsync(Guid eventId, AttendeeStatus status, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(ea => ea.EventId == eventId && ea.Status == status)
            .OrderBy(ea => ea.LastName)
            .ThenBy(ea => ea.FirstName)
            .ToListAsync(cancellationToken);
    }

    public async Task<EventAttendee?> GetByEmailAsync(Guid eventId, string email, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .FirstOrDefaultAsync(ea => ea.EventId == eventId && ea.Email == email, cancellationToken);
    }

    public async Task<EventAttendee> InviteAsync(Guid attendeeId, CancellationToken cancellationToken = default)
    {
        var attendee = await GetByIdAsync(attendeeId, cancellationToken);
        if (attendee == null)
            throw new InvalidOperationException($"Attendee with ID {attendeeId} not found");

        attendee.Invite();
        return await UpdateAsync(attendee, cancellationToken);
    }

    public async Task<EventAttendee> ConfirmAsync(Guid attendeeId, CancellationToken cancellationToken = default)
    {
        var attendee = await GetByIdAsync(attendeeId, cancellationToken);
        if (attendee == null)
            throw new InvalidOperationException($"Attendee with ID {attendeeId} not found");

        attendee.Confirm();
        return await UpdateAsync(attendee, cancellationToken);
    }

    public async Task<EventAttendee> CheckInAsync(Guid attendeeId, CancellationToken cancellationToken = default)
    {
        var attendee = await GetByIdAsync(attendeeId, cancellationToken);
        if (attendee == null)
            throw new InvalidOperationException($"Attendee with ID {attendeeId} not found");

        attendee.CheckIn();
        return await UpdateAsync(attendee, cancellationToken);
    }

    public async Task<EventAttendee> CheckOutAsync(Guid attendeeId, CancellationToken cancellationToken = default)
    {
        var attendee = await GetByIdAsync(attendeeId, cancellationToken);
        if (attendee == null)
            throw new InvalidOperationException($"Attendee with ID {attendeeId} not found");

        attendee.CheckOut();
        return await UpdateAsync(attendee, cancellationToken);
    }

    public async Task<EventAttendee> CancelAsync(Guid attendeeId, CancellationToken cancellationToken = default)
    {
        var attendee = await GetByIdAsync(attendeeId, cancellationToken);
        if (attendee == null)
            throw new InvalidOperationException($"Attendee with ID {attendeeId} not found");

        attendee.Cancel();
        return await UpdateAsync(attendee, cancellationToken);
    }

    public async Task<EventAttendee> MarkAsNoShowAsync(Guid attendeeId, CancellationToken cancellationToken = default)
    {
        var attendee = await GetByIdAsync(attendeeId, cancellationToken);
        if (attendee == null)
            throw new InvalidOperationException($"Attendee with ID {attendeeId} not found");

        attendee.MarkAsNoShow();
        return await UpdateAsync(attendee, cancellationToken);
    }

    public async Task<BulkInvitationResultDto> BulkInviteAsync(BulkInvitationRequestDto request, CancellationToken cancellationToken = default)
    {
        var eventEntity = await _context.Events.FindAsync(request.EventId);
        if (eventEntity == null)
            throw new InvalidOperationException($"Event with ID {request.EventId} not found");

        var invitations = request.Invitations.Select(inv => (
            inv.FirstName, inv.LastName, inv.Email, inv.Company, inv.Position, inv.IsVip, inv.CustomFields
        ));

        var result = await _attendeeManagementService.ProcessBulkInvitationsAsync(eventEntity, invitations);

        return new BulkInvitationResultDto
        {
            TotalInvitations = result.Total,
            SuccessfulInvitations = result.Success,
            FailedInvitations = result.Failed,
            Errors = result.Errors,
            InvitationStatuses = result.Statuses.Select(s => new AttendeeInvitationStatusDto
            {
                Email = s.Email,
                Success = s.Success,
                ErrorMessage = s.Error,
                AttendeeId = s.AttendeeId
            }).ToList()
        };
    }

    public async Task<SeatingArrangementDto> OptimizeSeatingAsync(SeatingOptimizationRequestDto request, CancellationToken cancellationToken = default)
    {
        var eventEntity = await _context.Events
            .Include(e => e.Attendees)
            .FirstOrDefaultAsync(e => e.Id == request.EventId, cancellationToken);

        if (eventEntity == null)
            throw new InvalidOperationException($"Event with ID {request.EventId} not found");

        var layout = ("Default", 100, new Dictionary<string, object>());
        var result = _attendeeManagementService.OptimizeSeatingArrangement(eventEntity, eventEntity.Attendees, layout);

        return new SeatingArrangementDto
        {
            TableAssignments = result.TableAssignments.ToDictionary(
                kvp => kvp.Key,
                kvp => kvp.Value.Select(ea => new EventAttendeeDto
                {
                    Id = ea.Id,
                    FirstName = ea.FirstName,
                    LastName = ea.LastName,
                    Email = ea.Email,
                    Company = ea.Company,
                    Status = ea.Status,
                    IsVip = ea.IsVip,
                    IsKeynoteSpeaker = ea.IsKeynoteSpeaker,
                    DietaryRestrictions = ea.DietaryRestrictions,
                    SpecialNeeds = ea.SpecialNeeds
                }).ToList()
            ),
            AttendeePositions = result.Positions.ToDictionary(
                kvp => kvp.Key,
                kvp => new SeatingPositionDto
                {
                    TableNumber = kvp.Value.Table,
                    SeatNumber = kvp.Value.Seat,
                    Position = kvp.Value.Position
                }
            ),
            SpecialArrangements = result.SpecialArrangements
        };
    }

    public async Task<EventAttendee> AssignSeatingAsync(Guid attendeeId, int? tableNumber, int? seatNumber, CancellationToken cancellationToken = default)
    {
        var attendee = await GetByIdAsync(attendeeId, cancellationToken);
        if (attendee == null)
            throw new InvalidOperationException($"Attendee with ID {attendeeId} not found");

        attendee.AssignSeating(tableNumber, seatNumber);
        return await UpdateAsync(attendee, cancellationToken);
    }

    public async Task<string> GenerateQrCodeAsync(Guid attendeeId, CancellationToken cancellationToken = default)
    {
        var attendee = await _dbSet
            .Include(ea => ea.Event)
            .FirstOrDefaultAsync(ea => ea.Id == attendeeId, cancellationToken);

        if (attendee == null)
            throw new InvalidOperationException($"Attendee with ID {attendeeId} not found");

        return _attendeeManagementService.GenerateCheckInQrCode(attendee, attendee.Event);
    }

    public async Task<int> GetAttendeeCountAsync(Guid eventId, AttendeeStatus? status = null, CancellationToken cancellationToken = default)
    {
        var query = _dbSet.Where(ea => ea.EventId == eventId);
        
        if (status.HasValue)
        {
            query = query.Where(ea => ea.Status == status.Value);
        }

        return await query.CountAsync(cancellationToken);
    }

    public async Task<IEnumerable<EventAttendee>> SearchAttendeesAsync(Guid eventId, string searchTerm, CancellationToken cancellationToken = default)
    {
        var query = _dbSet.Where(ea => ea.EventId == eventId);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var searchLower = searchTerm.ToLower();
            query = query.Where(ea =>
                ea.FirstName.ToLower().Contains(searchLower) ||
                ea.LastName.ToLower().Contains(searchLower) ||
                ea.Email.ToLower().Contains(searchLower) ||
                ea.Company.ToLower().Contains(searchLower));
        }

        return await query
            .OrderBy(ea => ea.LastName)
            .ThenBy(ea => ea.FirstName)
            .ToListAsync(cancellationToken);
    }

    public async Task<NameBadgeDto> GenerateNameBadgeAsync(Guid attendeeId, CancellationToken cancellationToken = default)
    {
        var attendee = await _dbSet
            .Include(ea => ea.Event)
            .FirstOrDefaultAsync(ea => ea.Id == attendeeId, cancellationToken);

        if (attendee == null)
            throw new InvalidOperationException($"Attendee with ID {attendeeId} not found");

        var result = _attendeeManagementService.GenerateNameBadge(attendee, attendee.Event);

        return new NameBadgeDto
        {
            DisplayName = result.DisplayName,
            Title = result.Title,
            Company = result.Company,
            BadgeColor = result.BadgeColor,
            IsVip = result.IsVip,
            IsSpeaker = result.IsSpeaker,
            QrCode = result.QrCode
        };
    }

    public async Task<AccommodationValidationResultDto> ValidateAccommodationsAsync(Guid attendeeId, CancellationToken cancellationToken = default)
    {
        var attendee = await _dbSet
            .Include(ea => ea.Event)
            .FirstOrDefaultAsync(ea => ea.Id == attendeeId, cancellationToken);

        if (attendee == null)
            throw new InvalidOperationException($"Attendee with ID {attendeeId} not found");

        var result = _attendeeManagementService.ValidateSpecialAccommodations(attendee, attendee.Event);

        return new AccommodationValidationResultDto
        {
            CanAccommodate = result.CanAccommodate,
            AccommodatedNeeds = result.AccommodatedNeeds,
            UnmetNeeds = result.UnmetNeeds,
            AdditionalCost = result.AdditionalCost,
            Recommendations = result.Recommendations
        };
    }
}