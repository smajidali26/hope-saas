using Hope.Application.Common.Interfaces.Events;
using Hope.Application.Common.Interfaces.Domain;
using Hope.Application.DTOs.Requests;
using Hope.Application.DTOs.Responses;
using Hope.Core.Entities.Events;
using Hope.Core.Entities;
using Hope.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hope.Infrastructure.Services.Events;

/// <summary>
/// Implementation of EventAnalytics service
/// </summary>
public class EventAnalyticsService : IEventAnalyticsService
{
    private readonly HopeDbContext _context;
    private readonly ILogger<EventAnalyticsService> _logger;
    private readonly IEventManagementService _eventManagementService;

    public EventAnalyticsService(
        HopeDbContext context,
        ILogger<EventAnalyticsService> logger,
        IEventManagementService eventManagementService)
    {
        _context = context;
        _logger = logger;
        _eventManagementService = eventManagementService;
    }

    public async Task<EventMetrics> GetEventMetricsAsync(Guid hotelId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
    {
        var events = await _context.Events
            .Where(e => e.HotelId == hotelId && e.StartDateTime >= startDate && e.EndDateTime <= endDate)
            .ToListAsync(cancellationToken);

        var totalEvents = events.Count;
        var completedEvents = events.Count(e => e.Status == EventStatus.Completed);
        var cancelledEvents = events.Count(e => e.Status == EventStatus.Cancelled);
        var totalRevenue = events.Where(e => e.Status == EventStatus.Completed).Sum(e => e.TotalCost);
        var totalAttendees = events.Where(e => e.Status == EventStatus.Completed).Sum(e => e.ActualAttendees);

        return new EventMetrics
        {
            TotalEvents = totalEvents,
            CompletedEvents = completedEvents,
            CancelledEvents = cancelledEvents,
            TotalRevenue = totalRevenue,
            AverageEventRevenue = completedEvents > 0 ? totalRevenue / completedEvents : 0,
            TotalAttendees = totalAttendees,
            AverageAttendeesPerEvent = completedEvents > 0 ? (decimal)totalAttendees / completedEvents : 0,
            SpaceUtilizationRate = 0.75m, // Would calculate from actual space usage
            CancellationRate = totalEvents > 0 ? (decimal)cancelledEvents / totalEvents : 0
        };
    }

    public async Task<IEnumerable<EventRevenueAnalytics>> GetRevenueAnalyticsAsync(Guid hotelId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
    {
        var events = await _context.Events
            .Where(e => e.HotelId == hotelId && e.StartDateTime >= startDate && e.EndDateTime <= endDate && e.Status == EventStatus.Completed)
            .GroupBy(e => e.StartDateTime.Date)
            .Select(g => new EventRevenueAnalytics
            {
                Date = g.Key,
                Revenue = g.Sum(e => e.TotalCost),
                EventCount = g.Count(),
                AverageRevenuePerEvent = g.Average(e => e.TotalCost)
            })
            .OrderBy(r => r.Date)
            .ToListAsync(cancellationToken);

        return events;
    }

    public async Task<EventSpaceUtilization> GetSpaceUtilizationAsync(Guid eventSpaceId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
    {
        var eventSpace = await _context.EventSpaces
            .Include(es => es.Events.Where(e => e.StartDateTime >= startDate && e.EndDateTime <= endDate))
            .FirstOrDefaultAsync(es => es.Id == eventSpaceId, cancellationToken);

        if (eventSpace == null)
            throw new InvalidOperationException($"Event space with ID {eventSpaceId} not found");

        var totalHours = (decimal)(endDate - startDate).TotalHours;
        var bookedHours = eventSpace.Events.Sum(e => (decimal)(e.EndDateTime - e.StartDateTime).TotalHours);
        var revenue = eventSpace.Events.Where(e => e.Status == EventStatus.Completed).Sum(e => e.TotalCost);

        return new EventSpaceUtilization
        {
            EventSpaceId = eventSpaceId,
            EventSpaceName = eventSpace.Name,
            UtilizationRate = totalHours > 0 ? bookedHours / totalHours : 0,
            TotalBookedHours = (int)bookedHours,
            TotalAvailableHours = (int)totalHours,
            Revenue = revenue,
            RevenuePerHour = bookedHours > 0 ? revenue / bookedHours : 0
        };
    }

    public async Task<IEnumerable<AttendanceAnalytics>> GetAttendanceAnalyticsAsync(Guid hotelId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
    {
        var events = await _context.Events
            .Where(e => e.HotelId == hotelId && e.StartDateTime >= startDate && e.EndDateTime <= endDate && e.Status == EventStatus.Completed)
            .Include(e => e.Attendees)
            .GroupBy(e => e.StartDateTime.Date)
            .Select(g => new AttendanceAnalytics
            {
                Date = g.Key,
                ExpectedAttendees = g.Sum(e => e.ExpectedAttendees),
                ActualAttendees = g.Sum(e => e.ActualAttendees),
                AttendanceRate = g.Sum(e => e.ExpectedAttendees) > 0 ? (decimal)g.Sum(e => e.ActualAttendees) / g.Sum(e => e.ExpectedAttendees) : 0,
                NoShowCount = g.SelectMany(e => e.Attendees).Count(a => a.Status == AttendeeStatus.NoShow),
                NoShowRate = g.SelectMany(e => e.Attendees).Count() > 0 ? 
                    (decimal)g.SelectMany(e => e.Attendees).Count(a => a.Status == AttendeeStatus.NoShow) / g.SelectMany(e => e.Attendees).Count() : 0
            })
            .OrderBy(a => a.Date)
            .ToListAsync(cancellationToken);

        return events;
    }

    public async Task<CustomerSatisfactionMetrics> GetCustomerSatisfactionAsync(Guid hotelId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
    {
        // Simulate customer satisfaction metrics (would integrate with feedback system)
        await Task.Delay(100, cancellationToken); // Simulate async operation

        return new CustomerSatisfactionMetrics
        {
            AverageRating = 4.2m,
            TotalReviews = 150,
            RatingDistribution = new Dictionary<int, int>
            {
                { 5, 80 },
                { 4, 45 },
                { 3, 20 },
                { 2, 3 },
                { 1, 2 }
            },
            TopComplaints = new List<string> { "Setup delays", "Sound quality", "Catering timing" },
            TopPraises = new List<string> { "Professional staff", "Great venue", "Excellent organization" }
        };
    }

    public async Task<IEnumerable<EventTrend>> GetEventTrendsAsync(Guid hotelId, int months = 12, CancellationToken cancellationToken = default)
    {
        var startDate = DateTime.UtcNow.AddMonths(-months);
        var events = await _context.Events
            .Where(e => e.HotelId == hotelId && e.StartDateTime >= startDate)
            .GroupBy(e => new { e.StartDateTime.Year, e.StartDateTime.Month })
            .Select(g => new EventTrend
            {
                Month = new DateTime(g.Key.Year, g.Key.Month, 1),
                EventCount = g.Count(),
                Revenue = g.Where(e => e.Status == EventStatus.Completed).Sum(e => e.TotalCost),
                AttendeeCount = g.Where(e => e.Status == EventStatus.Completed).Sum(e => e.ActualAttendees),
                GrowthRate = 0 // Would calculate month-over-month growth
            })
            .OrderBy(t => t.Month)
            .ToListAsync(cancellationToken);

        // Calculate growth rates
        for (int i = 1; i < events.Count(); i++)
        {
            var current = events.ElementAt(i);
            var previous = events.ElementAt(i - 1);
            current.GrowthRate = previous.EventCount > 0 ? 
                ((decimal)(current.EventCount - previous.EventCount) / previous.EventCount) * 100 : 0;
        }

        return events;
    }

    public async Task<PopularityAnalytics> GetPopularEventTypesAsync(Guid hotelId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
    {
        var eventTypeStats = await _context.Events
            .Where(e => e.HotelId == hotelId && e.StartDateTime >= startDate && e.EndDateTime <= endDate)
            .GroupBy(e => e.Type)
            .Select(g => new
            {
                EventType = g.Key,
                EventCount = g.Count(),
                Revenue = g.Where(e => e.Status == EventStatus.Completed).Sum(e => e.TotalCost),
                TotalAttendees = g.Where(e => e.Status == EventStatus.Completed).Sum(e => e.ActualAttendees),
                AverageAttendees = g.Where(e => e.Status == EventStatus.Completed).Average(e => (decimal)e.ActualAttendees)
            })
            .OrderByDescending(x => x.EventCount)
            .FirstOrDefaultAsync(cancellationToken);

        if (eventTypeStats == null)
        {
            return new PopularityAnalytics
            {
                EventType = EventType.Conference,
                EventCount = 0,
                Revenue = 0,
                TotalAttendees = 0,
                AverageAttendees = 0,
                PopularityScore = 0
            };
        }

        return new PopularityAnalytics
        {
            EventType = eventTypeStats.EventType,
            EventCount = eventTypeStats.EventCount,
            Revenue = eventTypeStats.Revenue,
            TotalAttendees = eventTypeStats.TotalAttendees,
            AverageAttendees = eventTypeStats.AverageAttendees,
            PopularityScore = eventTypeStats.EventCount * 0.4m + (eventTypeStats.Revenue / 1000) * 0.6m // Custom scoring
        };
    }

    public async Task<CateringRequirementsDto> CalculateCateringRequirementsAsync(CateringRequirementsRequestDto request, CancellationToken cancellationToken = default)
    {
        var eventEntity = await _context.Events
            .Include(e => e.Attendees)
            .FirstOrDefaultAsync(e => e.Id == request.EventId, cancellationToken);

        if (eventEntity == null)
            throw new InvalidOperationException($"Event with ID {request.EventId} not found");

        var result = _eventManagementService.CalculateCateringRequirements(eventEntity, eventEntity.Attendees);

        return new CateringRequirementsDto
        {
            TotalAttendees = result.TotalAttendees,
            DietaryRestrictions = result.DietaryRestrictions,
            RecommendedMenuItems = result.MenuItems,
            EstimatedCost = result.Cost,
            SpecialRequirements = result.SpecialRequirements
        };
    }
}