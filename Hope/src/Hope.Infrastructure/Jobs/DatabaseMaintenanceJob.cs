using Quartz;
using Microsoft.Extensions.Logging;
using Hope.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Hope.Infrastructure.Jobs;

/// <summary>
/// Background job for database maintenance tasks using Quartz.NET
/// </summary>
[DisallowConcurrentExecution]
public class DatabaseMaintenanceJob : IJob
{
    private readonly HopeDbContext _context;
    private readonly ILogger<DatabaseMaintenanceJob> _logger;

    public DatabaseMaintenanceJob(HopeDbContext context, ILogger<DatabaseMaintenanceJob> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        _logger.LogInformation("Starting database maintenance job");

        try
        {
            // Clean up soft-deleted records older than 30 days
            await CleanupSoftDeletedRecords();

            // Update database statistics
            await UpdateDatabaseStatistics();

            // Clean up expired sessions
            await CleanupExpiredSessions();

            _logger.LogInformation("Database maintenance job completed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database maintenance job failed");
            throw;
        }
    }

    private async Task CleanupSoftDeletedRecords()
    {
        var cutoffDate = DateTime.UtcNow.AddDays(-30);
        var deletedCount = 0;
        
        try
        {
            // Clean up soft-deleted hotels
            var deletedHotels = await _context.Hotels
                .Where(h => h.IsDeleted && h.DeletedAt < cutoffDate)
                .ToListAsync();
            
            if (deletedHotels.Any())
            {
                _context.Hotels.RemoveRange(deletedHotels);
                deletedCount += deletedHotels.Count;
            }

            // Clean up soft-deleted rooms
            var deletedRooms = await _context.Rooms
                .Where(r => r.IsDeleted && r.DeletedAt < cutoffDate)
                .ToListAsync();
            
            if (deletedRooms.Any())
            {
                _context.Rooms.RemoveRange(deletedRooms);
                deletedCount += deletedRooms.Count;
            }

            // Clean up soft-deleted guests
            var deletedGuests = await _context.Guests
                .Where(g => g.IsDeleted && g.DeletedAt < cutoffDate)
                .ToListAsync();
            
            if (deletedGuests.Any())
            {
                _context.Guests.RemoveRange(deletedGuests);
                deletedCount += deletedGuests.Count;
            }

            // Clean up soft-deleted staff
            var deletedStaff = await _context.Staff
                .Where(s => s.IsDeleted && s.DeletedAt < cutoffDate)
                .ToListAsync();
            
            if (deletedStaff.Any())
            {
                _context.Staff.RemoveRange(deletedStaff);
                deletedCount += deletedStaff.Count;
            }

            if (deletedCount > 0)
            {
                await _context.SaveChangesAsync();
            }

            _logger.LogInformation("Cleaned up {DeletedCount} soft-deleted records older than {CutoffDate}", 
                deletedCount, cutoffDate);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to cleanup soft-deleted records");
            throw;
        }
    }

    private async Task UpdateDatabaseStatistics()
    {
        try
        {
            // Update database statistics for better query performance
            await _context.Database.ExecuteSqlRawAsync("UPDATE STATISTICS");
            _logger.LogInformation("Updated database statistics");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update database statistics");
            throw;
        }
    }

    private async Task CleanupExpiredSessions()
    {
        var expiredDate = DateTime.UtcNow;
        var cleanedCount = 0;
        
        try
        {
            // Clean up expired user sessions
            var expiredSessions = await _context.UserSessions
                .Where(s => s.ExpiresAt < expiredDate)
                .ToListAsync();

            if (expiredSessions.Any())
            {
                _context.UserSessions.RemoveRange(expiredSessions);
                cleanedCount += expiredSessions.Count;
            }

            // Clean up expired refresh tokens
            var expiredTokens = await _context.RefreshTokens
                .Where(t => t.ExpiresAt < expiredDate || t.IsRevoked)
                .ToListAsync();

            if (expiredTokens.Any())
            {
                _context.RefreshTokens.RemoveRange(expiredTokens);
                cleanedCount += expiredTokens.Count;
            }

            if (cleanedCount > 0)
            {
                await _context.SaveChangesAsync();
            }

            _logger.LogInformation("Cleaned up {CleanedCount} expired sessions and tokens before {ExpiredDate}", 
                cleanedCount, expiredDate);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to cleanup expired sessions");
            throw;
        }
    }
}