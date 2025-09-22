using Hope.Application.Common.Interfaces.Domain;
using Hope.Core.Entities;
using Hope.Core.Entities.Events;
using Hope.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hope.Infrastructure.Services.Domain;

/// <summary>
/// Domain service implementation for event management business logic
/// </summary>
public class EventManagementService : IEventManagementService
{
    private readonly HopeDbContext _context;
    private readonly ILogger<EventManagementService> _logger;

    public EventManagementService(HopeDbContext context, ILogger<EventManagementService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public decimal CalculateEventSpacePrice(EventSpace eventSpace, DateTime startDateTime, DateTime endDateTime, EventType eventType)
    {
        var duration = endDateTime - startDateTime;
        var basePrice = eventSpace.BasePrice;
        var totalPrice = basePrice * (decimal)duration.TotalHours;

        // Apply event type multipliers
        var eventTypeMultiplier = eventType switch
        {
            EventType.Wedding => 1.5m,
            EventType.Corporate => 1.2m,
            EventType.Gala => 1.4m,
            EventType.Conference => 1.1m,
            EventType.Meeting => 1.0m,
            _ => 1.0m
        };

        // Apply seasonal pricing (simplified)
        var seasonalMultiplier = GetSeasonalMultiplier(startDateTime);

        // Apply weekend premium
        var weekendMultiplier = IsWeekend(startDateTime) ? 1.3m : 1.0m;

        return totalPrice * eventTypeMultiplier * seasonalMultiplier * weekendMultiplier;
    }

    public async Task<(bool IsAvailable, List<string> Conflicts, List<string> Warnings, DateTime? SuggestedStart, DateTime? SuggestedEnd)> 
        ValidateEventSchedulingAsync(Guid eventSpaceId, DateTime startDateTime, DateTime endDateTime, Guid? excludeEventId = null)
    {
        var conflicts = new List<string>();
        var warnings = new List<string>();

        var eventSpace = await _context.EventSpaces
            .Include(es => es.Events)
            .Include(es => es.UnavailablePeriods)
            .FirstOrDefaultAsync(es => es.Id == eventSpaceId);

        if (eventSpace == null)
        {
            conflicts.Add("Event space not found");
            return (false, conflicts, warnings, null, null);
        }

        // Check if space is available
        if (!eventSpace.IsAvailable(startDateTime, endDateTime, excludeEventId))
        {
            conflicts.Add("Event space is not available during the requested time");
        }

        // Check minimum booking requirements
        if (!eventSpace.MeetsMinimumBookingRequirement(startDateTime, endDateTime))
        {
            warnings.Add($"Booking duration is less than minimum required");
        }

        // Check advance notice
        if (!eventSpace.HasSufficientAdvanceNotice(DateTime.UtcNow, startDateTime))
        {
            warnings.Add("Insufficient advance notice for booking");
        }

        // Suggest alternative times if conflicts exist
        DateTime? suggestedStart = null;
        DateTime? suggestedEnd = null;

        if (conflicts.Any())
        {
            var duration = endDateTime - startDateTime;
            suggestedStart = FindNextAvailableSlot(eventSpace, startDateTime, duration);
            if (suggestedStart.HasValue)
            {
                suggestedEnd = suggestedStart.Value.Add(duration);
            }
        }

        return (!conflicts.Any(), conflicts, warnings, suggestedStart, suggestedEnd);
    }

    public decimal CalculateTotalEventCost(Event eventEntity, IEnumerable<EventService> services, IEnumerable<EventEquipment> equipment)
    {
        var spaceRentalCost = eventEntity.EventSpace?.CalculateRentalCost(
            eventEntity.StartDateTime, 
            eventEntity.EndDateTime, 
            includeCleaningFee: true) ?? 0;

        var servicesCost = services.Sum(s => s.TotalPrice); // Use TotalPrice instead of TotalCost
        var equipmentCost = equipment.Sum(e => e.RentalCost * e.Quantity);

        return spaceRentalCost + servicesCost + equipmentCost;
    }

    public string GenerateEventNumber(Guid hotelId, EventType eventType, DateTime eventDate)
    {
        var typePrefix = eventType switch
        {
            EventType.Wedding => "WED",
            EventType.Corporate => "CORP",
            EventType.Conference => "CONF",
            EventType.Meeting => "MEET",
            EventType.Gala => "GALA",
            EventType.Reception => "RECEP",
            EventType.Banquet => "BANQ",
            _ => "EVT"
        };

        var hotelPrefix = hotelId.ToString("N")[..4].ToUpper();
        var dateString = eventDate.ToString("yyyyMMdd");
        var timeString = DateTime.UtcNow.ToString("HHmmss");

        return $"{typePrefix}-{hotelPrefix}-{dateString}-{timeString}";
    }

    public (string LayoutType, int RecommendedCapacity, Dictionary<string, object> Configuration, List<string> Equipment, decimal Cost) 
        RecommendLayout(EventSpace eventSpace, int attendeeCount, EventType eventType)
    {
        var layoutType = DetermineOptimalLayout(eventSpace, attendeeCount, eventType);
        var recommendedCapacity = Math.Min(attendeeCount, eventSpace.ComfortableCapacity);
        var configuration = new Dictionary<string, object>();
        var equipment = new List<string>();
        var additionalCost = 0m;

        switch (layoutType)
        {
            case "Theater":
                configuration["Rows"] = Math.Ceiling((double)attendeeCount / 20);
                configuration["SeatsPerRow"] = Math.Min(20, attendeeCount);
                equipment.AddRange(new[] { "Chairs", "Sound System", "Projector" });
                break;

            case "Banquet":
                var tablesNeeded = Math.Ceiling((double)attendeeCount / 10);
                configuration["Tables"] = tablesNeeded;
                configuration["SeatsPerTable"] = Math.Min(10, attendeeCount);
                equipment.AddRange(new[] { "Round Tables", "Chairs", "Linens", "Centerpieces" });
                additionalCost = (decimal)tablesNeeded * 50; // Table setup cost
                break;

            case "Classroom":
                configuration["Tables"] = Math.Ceiling((double)attendeeCount / 6);
                configuration["SeatsPerTable"] = 6;
                equipment.AddRange(new[] { "Tables", "Chairs", "Whiteboard", "Projector" });
                break;

            case "Reception":
                configuration["CocktailTables"] = Math.Ceiling((double)attendeeCount / 8);
                configuration["HighTables"] = Math.Ceiling((double)attendeeCount / 15);
                equipment.AddRange(new[] { "Cocktail Tables", "Bar Setup", "Sound System" });
                break;
        }

        return (layoutType, recommendedCapacity, configuration, equipment, additionalCost);
    }

    public bool ValidateAttendeeCapacity(EventSpace eventSpace, int attendeeCount, bool useComfortableCapacity = true)
    {
        var capacity = useComfortableCapacity ? eventSpace.ComfortableCapacity : eventSpace.MaxCapacity;
        return attendeeCount <= capacity;
    }

    public (int TotalAttendees, Dictionary<string, int> DietaryRestrictions, List<string> MenuItems, decimal Cost, List<string> SpecialRequirements)
        CalculateCateringRequirements(Event eventEntity, IEnumerable<EventAttendee> attendees)
    {
        var attendeesList = attendees.ToList();
        var totalAttendees = attendeesList.Count;
        
        var dietaryRestrictions = new Dictionary<string, int>
        {
            ["Vegetarian"] = 0,
            ["Vegan"] = 0,
            ["Gluten-Free"] = 0,
            ["Dairy-Free"] = 0,
            ["Kosher"] = 0,
            ["Halal"] = 0
        };

        var specialRequirements = new List<string>();
        var menuItems = new List<string>();

        // Analyze dietary restrictions (simplified - would need to parse from attendee data)
        foreach (var attendee in attendeesList)
        {
            if (!string.IsNullOrEmpty(attendee.DietaryRestrictions))
            {
                var restrictions = attendee.DietaryRestrictions.Split(',', StringSplitOptions.RemoveEmptyEntries);
                foreach (var restriction in restrictions)
                {
                    var trimmed = restriction.Trim();
                    if (dietaryRestrictions.ContainsKey(trimmed))
                    {
                        dietaryRestrictions[trimmed]++;
                    }
                }
            }
        }

        // Determine menu based on event type and time
        menuItems = GenerateMenuRecommendations(eventEntity.Type, eventEntity.StartDateTime);

        // Calculate estimated cost
        var costPerPerson = eventEntity.Type switch
        {
            EventType.Wedding => 75m,
            EventType.Corporate => 45m,
            EventType.Gala => 80m,
            EventType.Banquet => 65m,
            _ => 35m
        };

        var totalCost = totalAttendees * costPerPerson;

        // Add special requirements
        if (dietaryRestrictions.Values.Sum() > totalAttendees * 0.1) // More than 10% special diets
        {
            specialRequirements.Add("Multiple dietary accommodation stations required");
            totalCost *= 1.15m; // 15% upcharge for complex dietary needs
        }

        return (totalAttendees, dietaryRestrictions, menuItems, totalCost, specialRequirements);
    }

    public IEnumerable<(string Name, string Category, int Quantity, bool IsEssential, decimal Cost, string Justification)> 
        RecommendEquipment(EventSpace eventSpace, EventType eventType, int attendeeCount)
    {
        var recommendations = new List<(string Name, string Category, int Quantity, bool IsEssential, decimal Cost, string Justification)>();

        // Basic equipment based on event type
        switch (eventType)
        {
            case EventType.Conference:
            case EventType.Meeting:
                recommendations.AddRange(new[]
                {
                    ("Projector", "AV", 1, true, 150m, "Essential for presentations"),
                    ("Microphone System", "AV", 1, true, 200m, "Required for speaker amplification"),
                    ("Flip Chart", "Office", 2, false, 50m, "Useful for breakout sessions"),
                    ("WiFi Boosters", "Technology", (int)Math.Ceiling(attendeeCount / 50.0), true, 75m, "Ensure reliable internet connectivity")
                });
                break;

            case EventType.Wedding:
                recommendations.AddRange(new[]
                {
                    ("Sound System", "AV", 1, true, 300m, "Music and ceremony audio"),
                    ("Lighting Package", "Lighting", 1, true, 500m, "Ambient and dance lighting"),
                    ("Dance Floor", "Furniture", 1, false, 400m, "Standard for wedding receptions"),
                    ("Photo Booth", "Entertainment", 1, false, 250m, "Popular wedding entertainment")
                });
                break;

            case EventType.Corporate:
                recommendations.AddRange(new[]
                {
                    ("Registration Table", "Furniture", 1, true, 100m, "Check-in and welcome desk"),
                    ("Banner Stands", "Display", 4, false, 200m, "Branding and wayfinding"),
                    ("Coffee Station", "Catering", 1, true, 150m, "Essential for corporate events")
                });
                break;
        }

        // Add capacity-based equipment
        var chairsNeeded = Math.Max(0, attendeeCount - (eventSpace.Equipment?.Count(e => e.Category == "Seating") ?? 0));
        if (chairsNeeded > 0)
        {
            recommendations.Add(("Additional Chairs", "Furniture", chairsNeeded, true, chairsNeeded * 8m, "Insufficient seating capacity"));
        }

        return recommendations;
    }

    public (TimeSpan SetupTime, TimeSpan TeardownTime, List<string> SetupTasks, List<string> TeardownTasks, int StaffCount) 
        CalculateSetupTeardownTimes(Event eventEntity, IEnumerable<EventService> services)
    {
        var setupTime = TimeSpan.FromHours(2); // Base setup time
        var teardownTime = TimeSpan.FromHours(1); // Base teardown time
        var setupTasks = new List<string> { "Room preparation", "Basic furniture arrangement" };
        var teardownTasks = new List<string> { "Cleanup", "Furniture reset" };
        var staffCount = 2; // Base staff count

        // Add time based on event complexity
        foreach (var service in services)
        {
            switch (service.Category)
            {
                case EventServiceCategory.Catering:
                    setupTime = setupTime.Add(TimeSpan.FromMinutes(45));
                    teardownTime = teardownTime.Add(TimeSpan.FromMinutes(30));
                    setupTasks.Add("Catering station setup");
                    teardownTasks.Add("Catering cleanup");
                    staffCount++;
                    break;

                case EventServiceCategory.AudioVisual:
                    setupTime = setupTime.Add(TimeSpan.FromMinutes(60));
                    teardownTime = teardownTime.Add(TimeSpan.FromMinutes(20));
                    setupTasks.Add("AV equipment installation and testing");
                    teardownTasks.Add("AV equipment breakdown");
                    staffCount++;
                    break;

                case EventServiceCategory.Decoration:
                    setupTime = setupTime.Add(TimeSpan.FromMinutes(90));
                    teardownTime = teardownTime.Add(TimeSpan.FromMinutes(45));
                    setupTasks.Add("Decoration installation");
                    teardownTasks.Add("Decoration removal");
                    staffCount++;
                    break;
            }
        }

        // Event type adjustments
        switch (eventEntity.Type)
        {
            case EventType.Wedding:
                setupTime = setupTime.Add(TimeSpan.FromHours(1));
                teardownTime = teardownTime.Add(TimeSpan.FromMinutes(30));
                setupTasks.Add("Wedding-specific decoration setup");
                staffCount += 2;
                break;

            case EventType.Conference:
                setupTime = setupTime.Add(TimeSpan.FromMinutes(30));
                setupTasks.Add("Registration area setup");
                staffCount++;
                break;
        }

        return (setupTime, teardownTime, setupTasks, teardownTasks, staffCount);
    }

    public bool IsEventSpaceAvailableWithBuffer(EventSpace eventSpace, DateTime eventStart, DateTime eventEnd, 
        TimeSpan setupTime, TimeSpan teardownTime, Guid? excludeEventId = null)
    {
        var bufferedStart = eventStart.Subtract(setupTime);
        var bufferedEnd = eventEnd.Add(teardownTime);

        return eventSpace.IsAvailable(bufferedStart, bufferedEnd, excludeEventId);
    }

    #region Private Helper Methods

    private static decimal GetSeasonalMultiplier(DateTime date)
    {
        // Peak season multipliers (simplified)
        return date.Month switch
        {
            12 or 1 or 2 => 1.2m, // Winter holidays
            6 or 7 or 8 => 1.15m, // Summer peak
            5 or 9 or 10 => 1.1m, // Spring/Fall events
            _ => 1.0m
        };
    }

    private static bool IsWeekend(DateTime date)
    {
        return date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday;
    }

    private DateTime? FindNextAvailableSlot(EventSpace eventSpace, DateTime preferredStart, TimeSpan duration)
    {
        var checkDate = preferredStart;
        var maxSearchDays = 30; // Search up to 30 days ahead
        
        for (int i = 0; i < maxSearchDays; i++)
        {
            if (eventSpace.IsAvailable(checkDate, checkDate.Add(duration)))
            {
                return checkDate;
            }
            checkDate = checkDate.AddDays(1);
        }

        return null; // No available slot found
    }

    private static string DetermineOptimalLayout(EventSpace eventSpace, int attendeeCount, EventType eventType)
    {
        return eventType switch
        {
            EventType.Conference or EventType.Seminar or EventType.Training => "Theater",
            EventType.Wedding or EventType.Gala or EventType.Banquet => "Banquet",
            EventType.Meeting or EventType.Workshop => "Classroom",
            EventType.Reception or EventType.Social => "Reception",
            _ => attendeeCount > 50 ? "Theater" : "Classroom"
        };
    }

    private static List<string> GenerateMenuRecommendations(EventType eventType, DateTime eventTime)
    {
        var isBreakfast = eventTime.Hour < 11;
        var isLunch = eventTime.Hour >= 11 && eventTime.Hour < 16;
        var isDinner = eventTime.Hour >= 16;

        return eventType switch
        {
            EventType.Wedding when isDinner => new List<string>
            {
                "Three-course plated dinner",
                "Cocktail hour appetizers",
                "Wedding cake service",
                "Open bar package"
            },
            EventType.Corporate when isLunch => new List<string>
            {
                "Business lunch buffet",
                "Fresh salad station",
                "Coffee and tea service",
                "Assorted desserts"
            },
            EventType.Conference when isBreakfast => new List<string>
            {
                "Continental breakfast",
                "Fresh fruit selection",
                "Coffee and juice station",
                "Pastry assortment"
            },
            _ => new List<string>
            {
                "Catered meal service",
                "Beverage package",
                "Snack service"
            }
        };
    }

    #endregion
}