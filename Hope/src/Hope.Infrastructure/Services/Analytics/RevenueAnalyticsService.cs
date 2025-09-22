using Hope.Application.Common.Interfaces.Analytics;
using Hope.Core.Entities.Analytics;
using Hope.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hope.Infrastructure.Services.Analytics;

public class RevenueAnalyticsService : IRevenueAnalyticsService
{
    private readonly HopeDbContext _context;
    private readonly ILogger<RevenueAnalyticsService> _logger;

    public RevenueAnalyticsService(HopeDbContext context, ILogger<RevenueAnalyticsService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<RevenueAnalytics?> GetByHotelAndDateAsync(Guid hotelId, DateTime date, CancellationToken cancellationToken = default)
    {
        var dateOnly = date.Date;
        return await _context.RevenueAnalytics
            .FirstOrDefaultAsync(ra => ra.HotelId == hotelId && ra.Date.Date == dateOnly, cancellationToken);
    }

    public async Task<IEnumerable<RevenueAnalytics>> GetByHotelAsync(Guid hotelId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default)
    {
        return await _context.RevenueAnalytics
            .Where(ra => ra.HotelId == hotelId && 
                        ra.Date.Date >= fromDate.Date && 
                        ra.Date.Date <= toDate.Date)
            .OrderBy(ra => ra.Date)
            .ToListAsync(cancellationToken);
    }

    public async Task<RevenueAnalytics> GenerateAnalyticsAsync(Guid hotelId, DateTime date, CancellationToken cancellationToken = default)
    {
        var dateOnly = date.Date;
        
        // Get or create analytics record
        var analytics = await GetByHotelAndDateAsync(hotelId, dateOnly, cancellationToken);
        if (analytics == null)
        {
            analytics = new RevenueAnalytics
            {
                HotelId = hotelId,
                Date = dateOnly
            };
            _context.RevenueAnalytics.Add(analytics);
        }

        // Calculate room revenue from payments for that date
        var roomRevenue = await _context.Payments
            .Where(p => p.Reservation.Room.HotelId == hotelId &&
                       p.PaymentDate.Date == dateOnly &&
                       p.Status == Hope.Core.Entities.PaymentStatus.Completed)
            .SumAsync(p => p.Amount, cancellationToken);

        // Calculate service revenue
        var serviceRevenue = await _context.ServiceOrders
            .Where(so => so.Reservation.Room.HotelId == hotelId &&
                        so.OrderDate.Date == dateOnly &&
                        so.Status == Hope.Core.Entities.ServiceOrderStatus.Completed)
            .SumAsync(so => so.TotalPrice, cancellationToken);

        analytics.RoomRevenue = roomRevenue;
        analytics.ServiceRevenue = serviceRevenue;
        analytics.TotalRevenue = roomRevenue + serviceRevenue;

        await _context.SaveChangesAsync(cancellationToken);
        
        _logger.LogInformation("Generated revenue analytics for hotel {HotelId} on {Date}", hotelId, dateOnly);
        
        return analytics;
    }

    public async Task<decimal> GetTotalRevenueAsync(Guid hotelId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default)
    {
        return await _context.RevenueAnalytics
            .Where(ra => ra.HotelId == hotelId && 
                        ra.Date.Date >= fromDate.Date && 
                        ra.Date.Date <= toDate.Date)
            .SumAsync(ra => ra.TotalRevenue, cancellationToken);
    }

    public async Task<IEnumerable<(DateTime Date, decimal Revenue)>> GetRevenueTrendAsync(Guid hotelId, int days, CancellationToken cancellationToken = default)
    {
        var startDate = DateTime.Today.AddDays(-days);
        
        return await _context.RevenueAnalytics
            .Where(ra => ra.HotelId == hotelId && ra.Date >= startDate)
            .OrderBy(ra => ra.Date)
            .Select(ra => new { ra.Date, ra.TotalRevenue })
            .ToListAsync(cancellationToken)
            .ContinueWith(task => task.Result.Select(x => (x.Date, x.TotalRevenue)));
    }
}