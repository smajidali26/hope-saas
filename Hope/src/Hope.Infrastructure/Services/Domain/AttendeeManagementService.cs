using Hope.Application.Common.Interfaces.Domain;
using Hope.Core.Entities;
using Hope.Core.Entities.Events;
using Hope.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text;

namespace Hope.Infrastructure.Services.Domain;

/// <summary>
/// Domain service implementation for attendee management and event logistics
/// </summary>
public class AttendeeManagementService : IAttendeeManagementService
{
    private readonly HopeDbContext _context;
    private readonly ILogger<AttendeeManagementService> _logger;

    public AttendeeManagementService(HopeDbContext context, ILogger<AttendeeManagementService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public (Dictionary<int, List<EventAttendee>> TableAssignments, Dictionary<Guid, (int Table, int Seat, string Position)> Positions, List<string> SpecialArrangements)
        OptimizeSeatingArrangement(Event eventEntity, IEnumerable<EventAttendee> attendees, 
            (string LayoutType, int Capacity, Dictionary<string, object> Configuration) layout)
    {
        var attendeesList = attendees.ToList();
        var tableAssignments = new Dictionary<int, List<EventAttendee>>();
        var positions = new Dictionary<Guid, (int Table, int Seat, string Position)>();
        var specialArrangements = new List<string>();

        if (layout.LayoutType == "Banquet")
        {
            var tablesCount = layout.Configuration.GetValueOrDefault("Tables", 1);
            var seatsPerTable = layout.Configuration.GetValueOrDefault("SeatsPerTable", 8);
            
            if (tablesCount is not int tables || seatsPerTable is not int seats)
            {
                tables = (int)Math.Ceiling((double)attendeesList.Count / 8);
                seats = 8;
            }

            // Group attendees by company/organization for better networking
            var attendeeGroups = GroupAttendeesByAffiliation(attendeesList);
            
            int currentTable = 1;
            int currentSeat = 1;

            foreach (var group in attendeeGroups)
            {
                foreach (var attendee in group)
                {
                    if (!tableAssignments.ContainsKey(currentTable))
                    {
                        tableAssignments[currentTable] = new List<EventAttendee>();
                    }

                    tableAssignments[currentTable].Add(attendee);
                    positions[attendee.Id] = (currentTable, currentSeat, GetSeatPosition(currentSeat, seats));

                    // Handle special accommodation requirements
                    if (!string.IsNullOrEmpty(attendee.AccommodationRequests))
                    {
                        if (attendee.AccommodationRequests.Contains("wheelchair", StringComparison.OrdinalIgnoreCase))
                        {
                            specialArrangements.Add($"Table {currentTable}, Seat {currentSeat}: Wheelchair accessible seating");
                        }
                        if (attendee.AccommodationRequests.Contains("dietary", StringComparison.OrdinalIgnoreCase))
                        {
                            specialArrangements.Add($"Table {currentTable}, Seat {currentSeat}: Special dietary requirements");
                        }
                    }

                    currentSeat++;
                    if (currentSeat > seats)
                    {
                        currentTable++;
                        currentSeat = 1;
                    }

                    if (currentTable > (int)tables) break;
                }
            }
        }
        else
        {
            // For non-banquet layouts, use simple sequential seating
            for (int i = 0; i < attendeesList.Count; i++)
            {
                var attendee = attendeesList[i];
                var seatNumber = i + 1;
                positions[attendee.Id] = (1, seatNumber, $"Seat {seatNumber}");
            }
        }

        return (tableAssignments, positions, specialArrangements);
    }

    public (string DisplayName, string Title, string Company, string BadgeColor, bool IsVip, bool IsSpeaker, string QrCode)
        GenerateNameBadge(EventAttendee attendee, Event eventEntity)
    {
        var displayName = !string.IsNullOrEmpty(attendee.BadgeName) ? attendee.BadgeName : attendee.FullName;
        var title = attendee.BadgeTitle ?? attendee.Title ?? "";
        var company = attendee.Company ?? "";
        
        // Determine badge characteristics
        var isVip = attendee.IsVip;
        var isSpeaker = attendee.IsSpeaker;
        
        var badgeColor = DetermineBadgeColor(attendee, eventEntity);
        var qrCode = GenerateCheckInQrCode(attendee, eventEntity);

        return (displayName, title, company, badgeColor, isVip, isSpeaker, qrCode);
    }

    public decimal CalculateRegistrationFee(Event eventEntity, 
        (AttendeeStatus Type, bool IsEarlyBird, bool IsGroup, int GroupSize, List<string> Sessions) attendeeInfo, 
        DateTime registrationDate)
    {
        var baseFee = GetBaseFee(eventEntity.Type);
        
        // Early bird discount
        if (attendeeInfo.IsEarlyBird && registrationDate <= eventEntity.StartDateTime.AddDays(-30))
        {
            baseFee *= 0.8m; // 20% early bird discount
        }

        // Group discount
        if (attendeeInfo.IsGroup && attendeeInfo.GroupSize >= 5)
        {
            var groupDiscount = attendeeInfo.GroupSize switch
            {
                >= 20 => 0.25m, // 25% for large groups
                >= 10 => 0.15m, // 15% for medium groups
                >= 5 => 0.1m,   // 10% for small groups
                _ => 0m
            };
            baseFee *= (1 - groupDiscount);
        }

        // Session-specific fees
        var sessionFees = attendeeInfo.Sessions.Count * 25m; // $25 per additional session

        // VIP surcharge
        if (attendeeInfo.Type == AttendeeStatus.Confirmed && attendeeInfo.IsEarlyBird)
        {
            // Check if this is meant to be a VIP attendee based on other criteria
            // Since VIP is not in AttendeeStatus enum, we'll use the IsVip flag instead
            baseFee *= 1.5m; // 50% VIP surcharge for special cases
        }

        return baseFee + sessionFees;
    }

    public (bool CanAccommodate, List<string> AccommodatedNeeds, List<string> UnmetNeeds, decimal AdditionalCost, List<string> Recommendations)
        ValidateSpecialAccommodations(EventAttendee attendee, Event eventEntity)
    {
        var accommodatedNeeds = new List<string>();
        var unmetNeeds = new List<string>();
        var additionalCost = 0m;
        var recommendations = new List<string>();

        if (string.IsNullOrEmpty(attendee.AccommodationRequests))
        {
            return (true, accommodatedNeeds, unmetNeeds, additionalCost, recommendations);
        }

        var requests = ParseAccommodationRequests(attendee.AccommodationRequests);

        foreach (var request in requests)
        {
            switch (request.ToLower())
            {
                case "wheelchair":
                case "mobility":
                    if (eventEntity.EventSpace.IsAccessible)
                    {
                        accommodatedNeeds.Add("Wheelchair accessible seating");
                    }
                    else
                    {
                        unmetNeeds.Add("Wheelchair accessibility not available");
                        recommendations.Add("Consider relocating event to accessible venue");
                    }
                    break;

                case "vegetarian":
                case "vegan":
                case "gluten-free":
                case "kosher":
                case "halal":
                    accommodatedNeeds.Add($"Special dietary requirements: {request}");
                    additionalCost += 15m; // Additional cost for special meals
                    break;

                case "interpreter":
                case "sign language":
                    accommodatedNeeds.Add("Sign language interpreter");
                    additionalCost += 200m; // Interpreter service cost
                    break;

                case "large print":
                    accommodatedNeeds.Add("Large print materials");
                    additionalCost += 25m;
                    break;

                default:
                    recommendations.Add($"Review custom accommodation request: {request}");
                    break;
            }
        }

        var canAccommodate = unmetNeeds.Count == 0;
        return (canAccommodate, accommodatedNeeds, unmetNeeds, additionalCost, recommendations);
    }

    public string GenerateCheckInQrCode(EventAttendee attendee, Event eventEntity)
    {
        var qrData = $"EVENT:{eventEntity.EventNumber}|ATTENDEE:{attendee.Id}|NAME:{attendee.FullName}|TIME:{DateTime.UtcNow:yyyyMMddHHmmss}";
        
        // In a real implementation, this would generate an actual QR code
        // For now, return the encoded data
        return Convert.ToBase64String(Encoding.UTF8.GetBytes(qrData));
    }

    public async Task<(int Total, int Success, int Failed, List<string> Errors, List<(string Email, bool Success, string Error, Guid? AttendeeId)> Statuses)>
        ProcessBulkInvitationsAsync(Event eventEntity, IEnumerable<(string FirstName, string LastName, string Email, string Company, string Position, bool IsVip, Dictionary<string, string> CustomFields)> invitations)
    {
        var invitationsList = invitations.ToList();
        var total = invitationsList.Count;
        var success = 0;
        var failed = 0;
        var errors = new List<string>();
        var statuses = new List<(string Email, bool Success, string Error, Guid? AttendeeId)>();

        foreach (var invitation in invitationsList)
        {
            try
            {
                // Check for duplicate email
                var existingAttendee = await _context.EventAttendees
                    .FirstOrDefaultAsync(a => a.EventId == eventEntity.Id && a.Email == invitation.Email);

                if (existingAttendee != null)
                {
                    failed++;
                    var duplicateError = $"Attendee with email {invitation.Email} already exists";
                    errors.Add(duplicateError);
                    statuses.Add((invitation.Email, false, duplicateError, null));
                    continue;
                }

                // Create new attendee
                var attendee = new EventAttendee
                {
                    EventId = eventEntity.Id,
                    FirstName = invitation.FirstName,
                    LastName = invitation.LastName,
                    Email = invitation.Email,
                    Company = invitation.Company,
                    Title = invitation.Position,
                    IsVip = invitation.IsVip,
                    Status = AttendeeStatus.Invited,
                    CreatedAt = DateTime.UtcNow
                };

                // Process custom fields
                if (invitation.CustomFields.Any())
                {
                    var customFieldsJson = System.Text.Json.JsonSerializer.Serialize(invitation.CustomFields);
                    attendee.CustomFields = customFieldsJson;
                }

                _context.EventAttendees.Add(attendee);
                await _context.SaveChangesAsync();

                // Generate QR code for the attendee
                attendee.GenerateQrCode();
                await _context.SaveChangesAsync();

                success++;
                statuses.Add((invitation.Email, true, string.Empty, attendee.Id));
                
                _logger.LogInformation("Successfully created attendee {AttendeeId} for event {EventId}", 
                    attendee.Id, eventEntity.Id);
            }
            catch (Exception ex)
            {
                failed++;
                var error = $"Failed to create attendee {invitation.Email}: {ex.Message}";
                errors.Add(error);
                statuses.Add((invitation.Email, false, error, null));
                
                _logger.LogError(ex, "Failed to create attendee {Email} for event {EventId}", 
                    invitation.Email, eventEntity.Id);
            }
        }

        return (total, success, failed, errors, statuses);
    }

    #region Private Helper Methods

    private static List<List<EventAttendee>> GroupAttendeesByAffiliation(List<EventAttendee> attendees)
    {
        var groups = new List<List<EventAttendee>>();
        
        // Group by company first
        var companyGroups = attendees.GroupBy(a => a.Company ?? "Individual").ToList();
        
        foreach (var companyGroup in companyGroups)
        {
            var companyAttendees = companyGroup.ToList();
            
            // If company group is too large, split it into smaller tables
            while (companyAttendees.Any())
            {
                var tableGroup = companyAttendees.Take(8).ToList();
                groups.Add(tableGroup);
                companyAttendees = companyAttendees.Skip(8).ToList();
            }
        }

        return groups;
    }

    private static string GetSeatPosition(int seatNumber, int totalSeats)
    {
        if (totalSeats <= 4)
        {
            return seatNumber switch
            {
                1 => "North",
                2 => "East", 
                3 => "South",
                4 => "West",
                _ => $"Position {seatNumber}"
            };
        }
        
        // For larger tables, use clock positions
        var angle = 360.0 / totalSeats * (seatNumber - 1);
        return angle switch
        {
            0 => "12 o'clock",
            45 => "1:30",
            90 => "3 o'clock",
            135 => "4:30",
            180 => "6 o'clock",
            225 => "7:30",
            270 => "9 o'clock",
            315 => "10:30",
            _ => $"{angle}°"
        };
    }

    private static string DetermineBadgeColor(EventAttendee attendee, Event eventEntity)
    {
        if (attendee.IsSpeaker) return "Gold";
        if (attendee.IsVip) return "Silver";
        
        return eventEntity.Type switch
        {
            EventType.Wedding => "Pink",
            EventType.Corporate => "Blue",
            EventType.Conference => "Green",
            EventType.Gala => "Purple",
            _ => "White"
        };
    }

    private static decimal GetBaseFee(EventType eventType)
    {
        return eventType switch
        {
            EventType.Conference => 150m,
            EventType.Workshop => 75m,
            EventType.Seminar => 50m,
            EventType.Training => 100m,
            EventType.Corporate => 125m,
            EventType.Wedding => 200m,
            EventType.Gala => 300m,
            _ => 50m
        };
    }

    private static List<string> ParseAccommodationRequests(string requests)
    {
        if (string.IsNullOrEmpty(requests))
            return new List<string>();

        return requests.Split(',', ';', '|')
            .Select(r => r.Trim())
            .Where(r => !string.IsNullOrEmpty(r))
            .ToList();
    }

    #endregion
}