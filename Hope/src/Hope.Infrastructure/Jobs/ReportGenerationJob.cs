using Quartz;
using Microsoft.Extensions.Logging;
using Hope.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Hope.Infrastructure.Jobs;

/// <summary>
/// Background job for generating periodic reports using Quartz.NET
/// </summary>
[DisallowConcurrentExecution]
public class ReportGenerationJob : IJob
{
    private readonly HopeDbContext _context;
    private readonly ILogger<ReportGenerationJob> _logger;

    public ReportGenerationJob(HopeDbContext context, ILogger<ReportGenerationJob> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        _logger.LogInformation("Starting report generation job");

        try
        {
            // Generate daily occupancy reports
            await GenerateOccupancyReports();

            // Generate revenue reports
            await GenerateRevenueReports();

            // Generate guest analytics reports
            await GenerateGuestAnalyticsReports();

            // Generate operational metrics reports
            await GenerateOperationalMetricsReports();

            _logger.LogInformation("Report generation job completed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Report generation job failed");
            throw;
        }
    }

    private async Task GenerateOccupancyReports()
    {
        try
        {
            var hotels = await _context.Hotels
                .Where(h => !h.IsDeleted)
                .ToListAsync();
            
            var yesterday = DateTime.UtcNow.Date.AddDays(-1);
            
            foreach (var hotel in hotels)
            {
                // Get total rooms for the hotel
                var totalRooms = await _context.Rooms
                    .Where(r => r.HotelId == hotel.Id && !r.IsDeleted)
                    .CountAsync();

                // Get occupied rooms for yesterday by checking reservations through Room relationship
                var occupiedRooms = await _context.Reservations
                    .Where(r => r.Room.HotelId == hotel.Id && 
                               r.CheckInDate <= yesterday && 
                               r.CheckOutDate > yesterday &&
                               r.Status == Core.Entities.ReservationStatus.CheckedIn)
                    .CountAsync();

                var occupancyRate = totalRooms > 0 ? (decimal)occupiedRooms / totalRooms * 100 : 0;

                // Log the occupancy metrics (would store in analytics table in full implementation)
                _logger.LogInformation("Occupancy report for hotel {HotelId} on {Date}: {OccupancyRate}% ({OccupiedRooms}/{TotalRooms})", 
                    hotel.Id, yesterday, Math.Round(occupancyRate, 2), occupiedRooms, totalRooms);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate occupancy reports");
            throw;
        }
    }

    private async Task GenerateRevenueReports()
    {
        try
        {
            var hotels = await _context.Hotels
                .Where(h => !h.IsDeleted)
                .ToListAsync();
            
            var yesterday = DateTime.UtcNow.Date.AddDays(-1);
            var startOfMonth = new DateTime(yesterday.Year, yesterday.Month, 1);
            
            foreach (var hotel in hotels)
            {
                // Calculate daily revenue through Room relationship
                var dailyRevenue = await _context.Payments
                    .Where(p => p.Reservation.Room.HotelId == hotel.Id && 
                               p.PaymentDate.Date == yesterday &&
                               p.Status == Core.Entities.PaymentStatus.Completed)
                    .SumAsync(p => p.Amount);

                // Calculate monthly revenue to date
                var monthlyRevenue = await _context.Payments
                    .Where(p => p.Reservation.Room.HotelId == hotel.Id && 
                               p.PaymentDate.Date >= startOfMonth &&
                               p.PaymentDate.Date <= yesterday &&
                               p.Status == Core.Entities.PaymentStatus.Completed)
                    .SumAsync(p => p.Amount);

                // Log the revenue metrics (would store in analytics table in full implementation)
                _logger.LogInformation("Revenue report for hotel {HotelId} on {Date}: Daily ${DailyRevenue}, Monthly ${MonthlyRevenue}", 
                    hotel.Id, yesterday, dailyRevenue, monthlyRevenue);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate revenue reports");
            throw;
        }
    }

    private async Task GenerateGuestAnalyticsReports()
    {
        try
        {
            var hotels = await _context.Hotels
                .Where(h => !h.IsDeleted)
                .ToListAsync();
            
            var yesterday = DateTime.UtcNow.Date.AddDays(-1);
            
            foreach (var hotel in hotels)
            {
                // Calculate guest metrics
                var newGuests = await _context.Guests
                    .Where(g => g.CreatedAt.Date == yesterday)
                    .CountAsync();

                var checkIns = await _context.Reservations
                    .Where(r => r.Room.HotelId == hotel.Id && 
                               r.CheckInDate.Date == yesterday)
                    .CountAsync();

                var checkOuts = await _context.Reservations
                    .Where(r => r.Room.HotelId == hotel.Id && 
                               r.CheckOutDate.Date == yesterday)
                    .CountAsync();

                // Log the guest analytics (would store in analytics table in full implementation)
                _logger.LogInformation("Guest analytics for hotel {HotelId} on {Date}: {NewGuests} new registrations, {CheckIns} check-ins, {CheckOuts} check-outs", 
                    hotel.Id, yesterday, newGuests, checkIns, checkOuts);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate guest analytics reports");
            throw;
        }
    }

    private async Task GenerateOperationalMetricsReports()
    {
        try
        {
            var hotels = await _context.Hotels
                .Where(h => !h.IsDeleted)
                .ToListAsync();
            
            var yesterday = DateTime.UtcNow.Date.AddDays(-1);
            
            foreach (var hotel in hotels)
            {
                // Calculate operational metrics
                var activeStaff = await _context.Staff
                    .Where(s => s.HotelId == hotel.Id && !s.IsDeleted)
                    .CountAsync();

                var maintenanceRequests = await _context.MaintenanceRequests
                    .Where(mr => mr.Room.HotelId == hotel.Id && 
                                mr.ReportedDate.Date == yesterday)
                    .CountAsync();

                var completedMaintenanceRequests = await _context.MaintenanceRequests
                    .Where(mr => mr.Room.HotelId == hotel.Id && 
                                mr.CompletedDate.HasValue &&
                                mr.CompletedDate.Value.Date == yesterday)
                    .CountAsync();

                // Log the operational metrics (would store in analytics table in full implementation)
                _logger.LogInformation("Operational metrics for hotel {HotelId} on {Date}: {ActiveStaff} active staff, {MaintenanceRequests} maintenance requests created, {CompletedRequests} completed", 
                    hotel.Id, yesterday, activeStaff, maintenanceRequests, completedMaintenanceRequests);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate operational metrics reports");
            throw;
        }
    }
}