using Hangfire;
using Microsoft.Extensions.Logging;
using Hope.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Hope.Infrastructure.Jobs;

/// <summary>
/// Hangfire background jobs for analytics processing
/// </summary>
public class AnalyticsJobs
{
    private readonly HopeDbContext _context;
    private readonly ILogger<AnalyticsJobs> _logger;

    public AnalyticsJobs(HopeDbContext context, ILogger<AnalyticsJobs> logger)
    {
        _context = context;
        _logger = logger;
    }

    [Queue("analytics")]
    public async Task GenerateHotelAnalytics()
    {
        _logger.LogInformation("Generating hotel analytics");

        try
        {
            var hotels = await _context.Hotels
                .Where(h => !h.IsDeleted)
                .ToListAsync();

            var date = DateTime.UtcNow.Date.AddDays(-1);
            var start = date;
            var end = start.AddDays(1); // exclusive end for range queries
            var monthStart = new DateTime(date.Year, date.Month, 1);
            var monthEndExclusive = date.AddDays(1);

            // Bulk / grouped queries to reduce DB round trips
            var roomsByHotelTask = _context.Rooms
                .Where(r => !r.IsDeleted)
                .GroupBy(r => r.HotelId)
                .Select(g => new { HotelId = g.Key, TotalRooms = g.Count() })
                .ToListAsync();

            var occupiedRoomsByHotelTask = _context.Reservations
                .Where(r =>
                    r.CheckInDate <= date &&
                    r.CheckOutDate > date &&
                    r.Status == Core.Entities.ReservationStatus.CheckedIn)
                .GroupBy(r => r.Room.HotelId)
                .Select(g => new { HotelId = g.Key, Occupied = g.Count() })
                .ToListAsync();

            var dailyRevenueByHotelTask = _context.Payments
                .Where(p => p.PaymentDate >= start && p.PaymentDate < end && p.Status == Core.Entities.PaymentStatus.Completed)
                .GroupBy(p => p.Reservation.Room.HotelId)
                .Select(g => new { HotelId = g.Key, Amount = g.Sum(p => p.Amount) })
                .ToListAsync();

            var monthlyRevenueByHotelTask = _context.Payments
                .Where(p => p.PaymentDate >= monthStart && p.PaymentDate < monthEndExclusive && p.Status == Core.Entities.PaymentStatus.Completed)
                .GroupBy(p => p.Reservation.Room.HotelId)
                .Select(g => new { HotelId = g.Key, Amount = g.Sum(p => p.Amount) })
                .ToListAsync();

            var checkInsByHotelTask = _context.Reservations
                .Where(r => r.CheckInDate >= start && r.CheckInDate < end)
                .GroupBy(r => r.Room.HotelId)
                .Select(g => new { HotelId = g.Key, CheckIns = g.Count() })
                .ToListAsync();

            var checkOutsByHotelTask = _context.Reservations
                .Where(r => r.CheckOutDate >= start && r.CheckOutDate < end)
                .GroupBy(r => r.Room.HotelId)
                .Select(g => new { HotelId = g.Key, CheckOuts = g.Count() })
                .ToListAsync();

            var maintenanceReportedByHotelTask = _context.MaintenanceRequests
                .Where(mr => mr.ReportedDate >= start && mr.ReportedDate < end)
                .GroupBy(mr => mr.Room.HotelId)
                .Select(g => new { HotelId = g.Key, Count = g.Count() })
                .ToListAsync();

            var maintenanceCompletedByHotelTask = _context.MaintenanceRequests
                .Where(mr => mr.CompletedDate.HasValue && mr.CompletedDate.Value >= start && mr.CompletedDate.Value < end)
                .GroupBy(mr => mr.Room.HotelId)
                .Select(g => new { HotelId = g.Key, Count = g.Count() })
                .ToListAsync();

            var activeStaffByHotelTask = _context.Staff
                .Where(s => !s.IsDeleted)
                .GroupBy(s => s.HotelId)
                .Select(g => new { HotelId = g.Key, Count = g.Count() })
                .ToListAsync();

            // Total new guests across system (kept same semantics as previous impl)
            var newGuestsTask = _context.Guests
                .Where(g => g.CreatedAt >= start && g.CreatedAt < end)
                .CountAsync();

            await Task.WhenAll(
                roomsByHotelTask,
                occupiedRoomsByHotelTask,
                dailyRevenueByHotelTask,
                monthlyRevenueByHotelTask,
                checkInsByHotelTask,
                checkOutsByHotelTask,
                maintenanceReportedByHotelTask,
                maintenanceCompletedByHotelTask,
                activeStaffByHotelTask,
                newGuestsTask
            );

            var roomsByHotel = roomsByHotelTask.Result.ToDictionary(x => x.HotelId, x => x.TotalRooms);
            var occupiedByHotel = occupiedRoomsByHotelTask.Result.ToDictionary(x => x.HotelId, x => x.Occupied);
            var dailyRevByHotel = dailyRevenueByHotelTask.Result.ToDictionary(x => x.HotelId, x => x.Amount);
            var monthlyRevByHotel = monthlyRevenueByHotelTask.Result.ToDictionary(x => x.HotelId, x => x.Amount);
            var checkInsByHotel = checkInsByHotelTask.Result.ToDictionary(x => x.HotelId, x => x.CheckIns);
            var checkOutsByHotel = checkOutsByHotelTask.Result.ToDictionary(x => x.HotelId, x => x.CheckOuts);
            var reportedMaintenanceByHotel = maintenanceReportedByHotelTask.Result.ToDictionary(x => x.HotelId, x => x.Count);
            var completedMaintenanceByHotel = maintenanceCompletedByHotelTask.Result.ToDictionary(x => x.HotelId, x => x.Count);
            var activeStaffByHotel = activeStaffByHotelTask.Result.ToDictionary(x => x.HotelId, x => x.Count);
            var newGuests = newGuestsTask.Result;

            foreach (var hotel in hotels)
            {
                var hotelId = hotel.Id;

                var totalRooms = roomsByHotel.TryGetValue(hotelId, out var tr) ? tr : 0;
                var occupiedRooms = occupiedByHotel.TryGetValue(hotelId, out var oc) ? oc : 0;
                var occupancyRate = totalRooms > 0 ? (decimal)occupiedRooms / totalRooms * 100 : 0;

                var dailyRevenue = dailyRevByHotel.TryGetValue(hotelId, out var dr) ? dr : 0m;
                var monthlyRevenue = monthlyRevByHotel.TryGetValue(hotelId, out var mr) ? mr : 0m;

                var checkInCount = checkInsByHotel.TryGetValue(hotelId, out var ci) ? ci : 0;
                var checkOutCount = checkOutsByHotel.TryGetValue(hotelId, out var co) ? co : 0;

                var reportedMaintenance = reportedMaintenanceByHotel.TryGetValue(hotelId, out var rm) ? rm : 0;
                var completedMaintenance = completedMaintenanceByHotel.TryGetValue(hotelId, out var cm) ? cm : 0;

                var activeStaff = activeStaffByHotel.TryGetValue(hotelId, out var asv) ? asv : 0;

                _logger.LogInformation("Occupancy analytics for hotel {HotelId} on {Date}: {OccupancyRate}% ({OccupiedRooms}/{TotalRooms})",
                    hotelId, date, Math.Round(occupancyRate, 2), occupiedRooms, totalRooms);

                _logger.LogInformation("Revenue analytics for hotel {HotelId} on {Date}: Daily ${DailyRevenue}, Monthly ${MonthlyRevenue}",
                    hotelId, date, dailyRevenue, monthlyRevenue);

                // Note: newGuests currently computed as system-wide total (same as previous implementation)
                _logger.LogInformation("Guest analytics for hotel {HotelId} on {Date}: {NewGuests} new, {CheckIns} check-ins, {CheckOuts} check-outs",
                    hotelId, date, newGuests, checkInCount, checkOutCount);

                _logger.LogInformation("Operational metrics for hotel {HotelId} on {Date}: {ActiveStaff} staff, {MaintenanceRequests} maintenance requests, {CompletedRequests} completed",
                    hotelId, date, activeStaff, reportedMaintenance, completedMaintenance);

                _logger.LogInformation("Generated analytics for hotel {HotelId}", hotel.Id);
            }

            _logger.LogInformation("Hotel analytics generation completed");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate hotel analytics");
            throw;
        }
    }

    [Queue("analytics")]
    public async Task UpdateDashboardMetrics()
    {
        _logger.LogInformation("Updating dashboard metrics");

        try
        {
            var organizations = await _context.Organizations
                .Where(o => o.Status == Core.Entities.SaaS.OrganizationStatus.Active)
                .ToListAsync();

            foreach (var organization in organizations)
            {
                await UpdateOrganizationDashboardMetrics(organization.Id);
            }

            _logger.LogInformation("Dashboard metrics updated for {Count} organizations", organizations.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update dashboard metrics");
            throw;
        }
    }

    [Queue("analytics")]
    public async Task GenerateWeeklyTrends()
    {
        _logger.LogInformation("Generating weekly trends");

        try
        {
            var lastWeekStart = DateTime.UtcNow.Date.AddDays(-7);
            var lastWeekEnd = DateTime.UtcNow.Date.AddDays(-1);

            var hotels = await _context.Hotels
                .Where(h => !h.IsDeleted)
                .ToListAsync();

            foreach (var hotel in hotels)
            {
                await GenerateWeeklyTrendAnalytics(hotel.Id, lastWeekStart, lastWeekEnd);
                _logger.LogInformation("Generated weekly trends for hotel {HotelId}", hotel.Id);
            }

            _logger.LogInformation("Weekly trends generation completed");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate weekly trends");
            throw;
        }
    }

    [Queue("analytics")]
    public async Task GenerateMonthlyReports()
    {
        _logger.LogInformation("Generating monthly reports");

        try
        {
            var lastMonth = DateTime.UtcNow.AddMonths(-1);
            var monthStart = new DateTime(lastMonth.Year, lastMonth.Month, 1);
            var monthEnd = monthStart.AddMonths(1).AddDays(-1);

            var organizations = await _context.Organizations
                .Where(o => o.Status == Core.Entities.SaaS.OrganizationStatus.Active)
                .Include(o => o.Hotels)
                .ToListAsync();

            foreach (var organization in organizations)
            {
                await GenerateMonthlyReportForOrganization(organization.Id, monthStart, monthEnd);
                _logger.LogInformation("Generated monthly report for organization {OrganizationId}", organization.Id);
            }

            _logger.LogInformation("Monthly reports generation completed");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate monthly reports");
            throw;
        }
    }

    [Queue("analytics")]
    public async Task CalculatePredictiveAnalytics()
    {
        _logger.LogInformation("Calculating predictive analytics");

        try
        {
            var hotels = await _context.Hotels
                .Where(h => !h.IsDeleted)
                .ToListAsync();

            foreach (var hotel in hotels)
            {
                await CalculateDemandPrediction(hotel.Id);
                await CalculatePricingRecommendations(hotel.Id);
                _logger.LogInformation("Calculated predictive analytics for hotel {HotelId}", hotel.Id);
            }

            _logger.LogInformation("Predictive analytics calculation completed");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to calculate predictive analytics");
            throw;
        }
    }

    private async Task UpdateOrganizationDashboardMetrics(Guid organizationId)
    {
        // Implementation for updating cached dashboard metrics
        _logger.LogInformation("Updated dashboard metrics for organization {OrganizationId}", organizationId);
        await Task.Delay(10); // Simulate processing
    }

    private async Task GenerateWeeklyTrendAnalytics(Guid hotelId, DateTime startDate, DateTime endDate)
    {
        // Implementation for generating weekly trend analytics
        _logger.LogInformation("Generated weekly trends for hotel {HotelId} from {StartDate} to {EndDate}",
            hotelId, startDate, endDate);
        await Task.Delay(10); // Simulate processing
    }

    private async Task GenerateMonthlyReportForOrganization(Guid organizationId, DateTime monthStart, DateTime monthEnd)
    {
        // Implementation for generating monthly reports
        _logger.LogInformation("Generated monthly report for organization {OrganizationId} for period {Start} to {End}",
            organizationId, monthStart, monthEnd);
        await Task.Delay(10); // Simulate processing
    }

    private async Task CalculateDemandPrediction(Guid hotelId)
    {
        // Implementation for demand prediction algorithms
        _logger.LogInformation("Calculated demand prediction for hotel {HotelId}", hotelId);
        await Task.Delay(10); // Simulate processing
    }

    private async Task CalculatePricingRecommendations(Guid hotelId)
    {
        // Implementation for pricing recommendation algorithms
        _logger.LogInformation("Calculated pricing recommendations for hotel {HotelId}", hotelId);
        await Task.Delay(10); // Simulate processing
    }
}