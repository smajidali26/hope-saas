using Hangfire;
using Microsoft.Extensions.Logging;
using Hope.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Hope.Infrastructure.Jobs;

/// <summary>
/// Hangfire background jobs for database maintenance
/// </summary>
public class DatabaseMaintenanceJobs
{
    private readonly HopeDbContext _context;
    private readonly ILogger<DatabaseMaintenanceJobs> _logger;

    public DatabaseMaintenanceJobs(HopeDbContext context, ILogger<DatabaseMaintenanceJobs> logger)
    {
        _context = context;
        _logger = logger;
    }

    [Queue("maintenance")]
    public async Task CleanupExpiredSessions()
    {
        _logger.LogInformation("Starting expired sessions cleanup");
        var expiredDate = DateTime.UtcNow;
        
        try
        {
            // Clean up expired user sessions and refresh tokens
            var expiredSessions = await _context.UserSessions
                .Where(s => s.ExpiresAt < expiredDate)
                .ToListAsync();

            if (expiredSessions.Any())
            {
                _context.UserSessions.RemoveRange(expiredSessions);
                
                var expiredTokens = await _context.RefreshTokens
                    .Where(t => t.ExpiresAt < expiredDate || t.IsRevoked)
                    .ToListAsync();

                if (expiredTokens.Any())
                {
                    _context.RefreshTokens.RemoveRange(expiredTokens);
                }

                await _context.SaveChangesAsync();
                _logger.LogInformation("Cleaned up {SessionCount} expired sessions and {TokenCount} expired tokens", 
                    expiredSessions.Count, expiredTokens.Count);
            }
            else
            {
                _logger.LogInformation("No expired sessions found to cleanup");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to cleanup expired sessions");
            throw;
        }
    }

    [Queue("maintenance")]
    public async Task OptimizeDatabasePerformance()
    {
        _logger.LogInformation("Starting database optimization");
        
        try
        {
            // Update statistics for better query performance
            await _context.Database.ExecuteSqlRawAsync("UPDATE STATISTICS");
            
            // Rebuild fragmented indexes (for SQL Server)
            await _context.Database.ExecuteSqlRawAsync(@"
                DECLARE @sql NVARCHAR(MAX) = '';
                SELECT @sql = @sql + 'ALTER INDEX ' + i.name + ' ON ' + s.name + '.' + t.name + ' REBUILD;' + CHAR(13)
                FROM sys.indexes i
                INNER JOIN sys.tables t ON i.object_id = t.object_id
                INNER JOIN sys.schemas s ON t.schema_id = s.schema_id
                WHERE i.index_id > 0 AND i.name IS NOT NULL
                AND sys.dm_db_index_physical_stats(DB_ID(), i.object_id, i.index_id, NULL, 'LIMITED').avg_fragmentation_in_percent > 30;
                EXEC sp_executesql @sql;
            ");

            // Clean up old analytics data (older than 2 years)
            var cutoffDate = DateTime.UtcNow.AddYears(-2);
            await CleanupOldAnalyticsData(cutoffDate);

            _logger.LogInformation("Database optimization completed");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to optimize database");
            throw;
        }
    }

    [Queue("maintenance")]
    public async Task CleanupSoftDeletedRecords()
    {
        _logger.LogInformation("Starting soft-deleted records cleanup");
        var cutoffDate = DateTime.UtcNow.AddDays(-90); // Keep soft-deleted records for 90 days
        
        try
        {
            var totalCleaned = 0;

            // Clean up soft-deleted organizations (only if they don't have active subscriptions)
            var deletedOrgs = await _context.Organizations
                .Where(o => o.IsDeleted && o.DeletedAt < cutoffDate)
                .Where(o => !o.Subscriptions.Any(s => s.Status == Core.Entities.SaaS.SubscriptionStatus.Active))
                .ToListAsync();

            if (deletedOrgs.Any())
            {
                _context.Organizations.RemoveRange(deletedOrgs);
                totalCleaned += deletedOrgs.Count;
                _logger.LogInformation("Cleaned up {Count} soft-deleted organizations", deletedOrgs.Count);
            }

            // Clean up soft-deleted users
            var deletedUsers = await _context.Users
                .Where(u => u.IsDeleted && u.DeletedAt < cutoffDate)
                .ToListAsync();

            if (deletedUsers.Any())
            {
                _context.Users.RemoveRange(deletedUsers);
                totalCleaned += deletedUsers.Count;
                _logger.LogInformation("Cleaned up {Count} soft-deleted users", deletedUsers.Count);
            }

            // Clean up soft-deleted hotels
            var deletedHotels = await _context.Hotels
                .Where(h => h.IsDeleted && h.DeletedAt < cutoffDate)
                .ToListAsync();

            if (deletedHotels.Any())
            {
                _context.Hotels.RemoveRange(deletedHotels);
                totalCleaned += deletedHotels.Count;
                _logger.LogInformation("Cleaned up {Count} soft-deleted hotels", deletedHotels.Count);
            }

            // Clean up soft-deleted rooms
            var deletedRooms = await _context.Rooms
                .Where(r => r.IsDeleted && r.DeletedAt < cutoffDate)
                .ToListAsync();

            if (deletedRooms.Any())
            {
                _context.Rooms.RemoveRange(deletedRooms);
                totalCleaned += deletedRooms.Count;
                _logger.LogInformation("Cleaned up {Count} soft-deleted rooms", deletedRooms.Count);
            }

            // Clean up soft-deleted guests
            var deletedGuests = await _context.Guests
                .Where(g => g.IsDeleted && g.DeletedAt < cutoffDate)
                .ToListAsync();

            if (deletedGuests.Any())
            {
                _context.Guests.RemoveRange(deletedGuests);
                totalCleaned += deletedGuests.Count;
                _logger.LogInformation("Cleaned up {Count} soft-deleted guests", deletedGuests.Count);
            }

            if (totalCleaned > 0)
            {
                await _context.SaveChangesAsync();
            }

            _logger.LogInformation("Soft-deleted records cleanup completed. Total cleaned: {TotalCleaned}", totalCleaned);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to cleanup soft-deleted records");
            throw;
        }
    }

    [Queue("maintenance")]
    public async Task ArchiveOldData()
    {
        _logger.LogInformation("Starting old data archival");
        var cutoffDate = DateTime.UtcNow.AddYears(-5); // Archive data older than 5 years
        
        try
        {
            var totalArchived = 0;

            // Archive old reservations (completed or cancelled)
            var oldReservations = await _context.Reservations
                .Where(r => r.CheckOutDate < cutoffDate && 
                           (r.Status == Core.Entities.ReservationStatus.CheckedOut || 
                            r.Status == Core.Entities.ReservationStatus.Cancelled))
                .ToListAsync();

            if (oldReservations.Any())
            {
                // In a real implementation, you would move these to an archive table or storage
                // For now, we'll just log the count
                totalArchived += oldReservations.Count;
                _logger.LogInformation("Found {Count} old reservations for archival", oldReservations.Count);
            }

            // Archive old analytics data (using simplified check)
            var oldPayments = await _context.Payments
                .Where(p => p.PaymentDate < cutoffDate)
                .CountAsync();

            if (oldPayments > 0)
            {
                totalArchived += oldPayments;
                _logger.LogInformation("Found {Count} old payment records for archival", oldPayments);
            }

            _logger.LogInformation("Old data archival completed. Total identified for archival: {TotalArchived}", totalArchived);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to archive old data");
            throw;
        }
    }

    private async Task CleanupOldAnalyticsData(DateTime cutoffDate)
    {
        try
        {
            // For now, just log that we would clean up analytics data
            // In a full implementation, this would remove old analytics records
            _logger.LogInformation("Would cleanup analytics data older than {CutoffDate}", cutoffDate);
            await Task.Delay(10); // Simulate processing
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to cleanup old analytics data");
            throw;
        }
    }
}