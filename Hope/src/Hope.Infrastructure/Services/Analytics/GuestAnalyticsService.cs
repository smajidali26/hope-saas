using Hope.Application.Common.Interfaces.Analytics;
using Hope.Core.Entities.Analytics;
using Hope.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hope.Infrastructure.Services.Analytics;

public class GuestAnalyticsService : IGuestAnalyticsService
{
    private readonly HopeDbContext _context;
    private readonly ILogger<GuestAnalyticsService> _logger;

    public GuestAnalyticsService(HopeDbContext context, ILogger<GuestAnalyticsService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<GuestAnalytics?> GetByGuestIdAsync(Guid guestId, CancellationToken cancellationToken = default)
    {
        return await _context.GuestAnalytics
            .Include(ga => ga.Guest)
            .FirstOrDefaultAsync(ga => ga.GuestId == guestId, cancellationToken);
    }

    public async Task<IEnumerable<GuestAnalytics>> GetTopSpendersAsync(int count = 10, CancellationToken cancellationToken = default)
    {
        return await _context.GuestAnalytics
            .Include(ga => ga.Guest)
            .OrderByDescending(ga => ga.TotalSpent)
            .Take(count)
            .ToListAsync(cancellationToken);
    }

    public async Task<GuestAnalytics> UpdateAnalyticsAsync(Guid guestId, CancellationToken cancellationToken = default)
    {
        var guest = await _context.Guests
            .Include(g => g.Reservations)
                .ThenInclude(r => r.Payments)
            .Include(g => g.Reservations)
                .ThenInclude(r => r.ServiceOrders)
            .FirstOrDefaultAsync(g => g.Id == guestId, cancellationToken);

        if (guest == null)
            throw new InvalidOperationException($"Guest {guestId} not found");

        var analytics = await GetByGuestIdAsync(guestId, cancellationToken);
        if (analytics == null)
        {
            analytics = new GuestAnalytics { GuestId = guestId };
            _context.GuestAnalytics.Add(analytics);
        }

        // Calculate analytics
        var completedReservations = guest.Reservations
            .Where(r => r.Status == Hope.Core.Entities.ReservationStatus.CheckedOut)
            .ToList();

        analytics.TotalStays = completedReservations.Count;
        analytics.TotalSpent = completedReservations.Sum(r => r.PaidAmount);
        
        if (completedReservations.Any())
        {
            analytics.AverageStayDuration = (decimal)completedReservations
                .Average(r => (r.CheckOutDate - r.CheckInDate).TotalDays);
        }

        // Update the last analyzed timestamp
        analytics.LastAnalyzed = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        
        _logger.LogInformation("Updated analytics for guest {GuestId}", guestId);
        
        return analytics;
    }

    public async Task<decimal> CalculateGuestLifetimeValueAsync(Guid guestId, CancellationToken cancellationToken = default)
    {
        var analytics = await GetByGuestIdAsync(guestId, cancellationToken);
        return analytics?.TotalSpent ?? 0;
    }

    public async Task<string> DetermineGuestSegmentAsync(Guid guestId, CancellationToken cancellationToken = default)
    {
        var analytics = await GetByGuestIdAsync(guestId, cancellationToken);
        if (analytics == null) return "New";

        return analytics.TotalSpent switch
        {
            > 10000 => "VIP",
            > 5000 => "Premium",
            > 1000 => "Regular",
            _ => "Basic"
        };
    }
}