using Hope.Core.Entities;
using Hope.Core.Entities.Events;

namespace Hope.Application.Common.Interfaces.Domain;

/// <summary>
/// Domain service for attendee management and event logistics
/// </summary>
public interface IAttendeeManagementService
{
    /// <summary>
    /// Optimizes seating arrangements based on attendee preferences and event type
    /// Note: Returns basic seating data - use Application layer for DTO conversion
    /// </summary>
    (Dictionary<int, List<EventAttendee>> TableAssignments, Dictionary<Guid, (int Table, int Seat, string Position)> Positions, List<string> SpecialArrangements)
        OptimizeSeatingArrangement(Event eventEntity, IEnumerable<EventAttendee> attendees, 
            (string LayoutType, int Capacity, Dictionary<string, object> Configuration) layout);
    
    /// <summary>
    /// Generates personalized name badges for attendees
    /// Note: Returns basic badge data - use Application layer for DTO conversion
    /// </summary>
    (string DisplayName, string Title, string Company, string BadgeColor, bool IsVip, bool IsSpeaker, string QrCode)
        GenerateNameBadge(EventAttendee attendee, Event eventEntity);
    
    /// <summary>
    /// Calculates registration fees based on attendee type and early bird discounts
    /// </summary>
    decimal CalculateRegistrationFee(Event eventEntity, (AttendeeStatus Type, bool IsEarlyBird, bool IsGroup, int GroupSize, List<string> Sessions) attendeeInfo, DateTime registrationDate);
    
    /// <summary>
    /// Validates dietary restrictions and special needs accommodation
    /// Note: Returns basic validation data - use Application layer for DTO conversion
    /// </summary>
    (bool CanAccommodate, List<string> AccommodatedNeeds, List<string> UnmetNeeds, decimal AdditionalCost, List<string> Recommendations)
        ValidateSpecialAccommodations(EventAttendee attendee, Event eventEntity);
    
    /// <summary>
    /// Generates check-in QR codes for attendees
    /// </summary>
    string GenerateCheckInQrCode(EventAttendee attendee, Event eventEntity);
    
    /// <summary>
    /// Processes bulk attendee invitations
    /// Note: Returns basic invitation data - use Application layer for DTO conversion
    /// </summary>
    Task<(int Total, int Success, int Failed, List<string> Errors, List<(string Email, bool Success, string Error, Guid? AttendeeId)> Statuses)>
        ProcessBulkInvitationsAsync(Event eventEntity, IEnumerable<(string FirstName, string LastName, string Email, string Company, string Position, bool IsVip, Dictionary<string, string> CustomFields)> invitations);
}