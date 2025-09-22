using Hope.Core.Entities;
using Hope.Core.Entities.Events;

namespace Hope.Application.Common.Interfaces.Domain;

/// <summary>
/// Domain service for event management business logic and calculations
/// </summary>
public interface IEventManagementService
{
    /// <summary>
    /// Calculates optimal pricing for event space based on demand and seasonality
    /// </summary>
    decimal CalculateEventSpacePrice(EventSpace eventSpace, DateTime startDateTime, DateTime endDateTime, EventType eventType);
    
    /// <summary>
    /// Validates if an event can be scheduled without conflicts
    /// Note: Returns basic validation result - use Application layer for DTO conversion
    /// </summary>
    Task<(bool IsAvailable, List<string> Conflicts, List<string> Warnings, DateTime? SuggestedStart, DateTime? SuggestedEnd)> 
        ValidateEventSchedulingAsync(Guid eventSpaceId, DateTime startDateTime, DateTime endDateTime, Guid? excludeEventId = null);
    
    /// <summary>
    /// Calculates total event cost including all services and equipment
    /// </summary>
    decimal CalculateTotalEventCost(Event eventEntity, IEnumerable<EventService> services, IEnumerable<EventEquipment> equipment);
    
    /// <summary>
    /// Generates event number based on hotel and event type
    /// </summary>
    string GenerateEventNumber(Guid hotelId, EventType eventType, DateTime eventDate);
    
    /// <summary>
    /// Determines optimal event space layout based on attendee count and event type
    /// Note: Returns basic layout data - use Application layer for DTO conversion
    /// </summary>
    (string LayoutType, int RecommendedCapacity, Dictionary<string, object> Configuration, List<string> Equipment, decimal Cost) 
        RecommendLayout(EventSpace eventSpace, int attendeeCount, EventType eventType);
    
    /// <summary>
    /// Validates attendee capacity constraints
    /// </summary>
    bool ValidateAttendeeCapacity(EventSpace eventSpace, int attendeeCount, bool useComfortableCapacity = true);
    
    /// <summary>
    /// Calculates catering requirements based on event details
    /// Note: Returns basic catering data - use Application layer for DTO conversion
    /// </summary>
    (int TotalAttendees, Dictionary<string, int> DietaryRestrictions, List<string> MenuItems, decimal Cost, List<string> SpecialRequirements)
        CalculateCateringRequirements(Event eventEntity, IEnumerable<EventAttendee> attendees);
    
    /// <summary>
    /// Determines equipment requirements based on event type and space
    /// Note: Returns basic equipment data - use Application layer for DTO conversion
    /// </summary>
    IEnumerable<(string Name, string Category, int Quantity, bool IsEssential, decimal Cost, string Justification)> 
        RecommendEquipment(EventSpace eventSpace, EventType eventType, int attendeeCount);
    
    /// <summary>
    /// Calculates setup and teardown time requirements
    /// Note: Returns basic time data - use Application layer for DTO conversion
    /// </summary>
    (TimeSpan SetupTime, TimeSpan TeardownTime, List<string> SetupTasks, List<string> TeardownTasks, int StaffCount) 
        CalculateSetupTeardownTimes(Event eventEntity, IEnumerable<EventService> services);
    
    /// <summary>
    /// Validates event space availability including setup and teardown times
    /// </summary>
    bool IsEventSpaceAvailableWithBuffer(EventSpace eventSpace, DateTime eventStart, DateTime eventEnd, 
        TimeSpan setupTime, TimeSpan teardownTime, Guid? excludeEventId = null);
}