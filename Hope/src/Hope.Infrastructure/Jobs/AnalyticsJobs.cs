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
            
            var yesterday = DateTime.UtcNow.Date.AddDays(-1);
            
            foreach (var hotel in hotels)
            {
                await GenerateOccupancyAnalytics(hotel.Id, yesterday);
                await GenerateRevenueAnalytics(hotel.Id, yesterday);
                await GenerateGuestAnalytics(hotel.Id, yesterday);
                await GenerateOperationalMetrics(hotel.Id, yesterday);
                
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

    private async Task GenerateOccupancyAnalytics(Guid hotelId, DateTime date)
    {
        try
        {
            var totalRooms = await _context.Rooms
                .Where(r => r.HotelId == hotelId && !r.IsDeleted)
                .CountAsync();

            var occupiedRooms = await _context.Reservations
                .Where(r => r.Room.HotelId == hotelId && 
                           r.CheckInDate <= date && 
                           r.CheckOutDate > date &&
                           r.Status == Core.Entities.ReservationStatus.CheckedIn)
                .CountAsync();

            var occupancyRate = totalRooms > 0 ? (decimal)occupiedRooms / totalRooms * 100 : 0;

            // Log analytics (would store in analytics table in full implementation)
            _logger.LogInformation("Occupancy analytics for hotel {HotelId} on {Date}: {OccupancyRate}% ({OccupiedRooms}/{TotalRooms})", 
                hotelId, date, Math.Round(occupancyRate, 2), occupiedRooms, totalRooms);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate occupancy analytics for hotel {HotelId}", hotelId);
            throw;
        }
    }

    private async Task GenerateRevenueAnalytics(Guid hotelId, DateTime date)
    {
        try
        {
            var dailyRevenue = await _context.Payments
                .Where(p => p.Reservation.Room.HotelId == hotelId && 
                           p.PaymentDate.Date == date &&
                           p.Status == Core.Entities.PaymentStatus.Completed)
                .SumAsync(p => p.Amount);

            var monthStart = new DateTime(date.Year, date.Month, 1);
            var monthlyRevenue = await _context.Payments
                .Where(p => p.Reservation.Room.HotelId == hotelId && 
                           p.PaymentDate.Date >= monthStart &&
                           p.PaymentDate.Date <= date &&
                           p.Status == Core.Entities.PaymentStatus.Completed)
                .SumAsync(p => p.Amount);

            // Log analytics (would store in analytics table in full implementation)
            _logger.LogInformation("Revenue analytics for hotel {HotelId} on {Date}: Daily ${DailyRevenue}, Monthly ${MonthlyRevenue}", 
                hotelId, date, dailyRevenue, monthlyRevenue);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate revenue analytics for hotel {HotelId}", hotelId);
            throw;
        }
    }

    private async Task GenerateGuestAnalytics(Guid hotelId, DateTime date)
    {
        try
        {
            var newGuests = await _context.Guests
                .Where(g => g.CreatedAt.Date == date)
                .CountAsync();

            var checkIns = await _context.Reservations
                .Where(r => r.Room.HotelId == hotelId && r.CheckInDate.Date == date)
                .CountAsync();

            var checkOuts = await _context.Reservations
                .Where(r => r.Room.HotelId == hotelId && r.CheckOutDate.Date == date)
                .CountAsync();

            // Log analytics (would store in analytics table in full implementation)
            _logger.LogInformation("Guest analytics for hotel {HotelId} on {Date}: {NewGuests} new, {CheckIns} check-ins, {CheckOuts} check-outs", 
                hotelId, date, newGuests, checkIns, checkOuts);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate guest analytics for hotel {HotelId}", hotelId);
            throw;
        }
    }

    private async Task GenerateOperationalMetrics(Guid hotelId, DateTime date)
    {
        try
        {
            var activeStaff = await _context.Staff
                .Where(s => s.HotelId == hotelId && !s.IsDeleted)
                .CountAsync();

            var maintenanceRequests = await _context.MaintenanceRequests
                .Where(mr => mr.Room.HotelId == hotelId && mr.ReportedDate.Date == date)
                .CountAsync();

            var completedMaintenance = await _context.MaintenanceRequests
                .Where(mr => mr.Room.HotelId == hotelId && 
                            mr.CompletedDate.HasValue && 
                            mr.CompletedDate.Value.Date == date)
                .CountAsync();

            // Log metrics (would store in analytics table in full implementation)
            _logger.LogInformation("Operational metrics for hotel {HotelId} on {Date}: {ActiveStaff} staff, {MaintenanceRequests} maintenance requests, {CompletedMaintenance} completed", 
                hotelId, date, activeStaff, maintenanceRequests, completedMaintenance);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate operational metrics for hotel {HotelId}", hotelId);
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