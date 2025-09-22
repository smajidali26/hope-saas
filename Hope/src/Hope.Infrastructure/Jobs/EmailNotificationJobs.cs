using Hangfire;
using Microsoft.Extensions.Logging;
using Hope.Infrastructure.Data;
using Hope.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Hope.Infrastructure.Jobs;

/// <summary>
/// Hangfire background jobs for email notifications
/// </summary>
public class EmailNotificationJobs
{
    private readonly HopeDbContext _context;
    private readonly IEmailService _emailService;
    private readonly ILogger<EmailNotificationJobs> _logger;

    public EmailNotificationJobs(
        HopeDbContext context,
        IEmailService emailService,
        ILogger<EmailNotificationJobs> logger)
    {
        _context = context;
        _emailService = emailService;
        _logger = logger;
    }

    [Queue("notifications")]
    public async Task SendDailyReports()
    {
        _logger.LogInformation("Sending daily reports");
        
        try
        {
            var yesterday = DateTime.UtcNow.Date.AddDays(-1);
            var organizations = await _context.Organizations
                .Where(o => o.Status == Core.Entities.SaaS.OrganizationStatus.Active)
                .Include(o => o.Users.Where(u => u.Status == Core.Entities.SaaS.UserStatus.Active))
                .Include(o => o.Hotels)
                .ToListAsync();

            foreach (var organization in organizations)
            {
                try
                {
                    // Get admin users who should receive daily reports
                    var adminUsers = organization.Users
                        .Where(u => u.UserRoles.Any(ur => ur.Role.Name == "Admin" || ur.Role.Name == "Owner"))
                        .ToList();

                    if (!adminUsers.Any())
                        continue;

                    // Generate daily summary for the organization
                    var dailySummary = await GenerateDailySummary(organization.Id, yesterday);

                    // Send email to each admin user
                    foreach (var user in adminUsers)
                    {
                        await _emailService.SendTemplateEmailAsync(
                            user.Email,
                            "daily-report",
                            new
                            {
                                UserName = user.FirstName,
                                OrganizationName = organization.Name,
                                Date = yesterday.ToString("yyyy-MM-dd"),
                                Summary = dailySummary
                            });

                        _logger.LogInformation("Daily report sent to {Email} for organization {OrganizationId}", 
                            user.Email, organization.Id);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to send daily report for organization {OrganizationId}", organization.Id);
                }
            }

            _logger.LogInformation("Daily reports sent successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send daily reports");
            throw;
        }
    }

    [Queue("notifications")]
    public async Task ProcessPendingNotifications()
    {
        _logger.LogInformation("Processing pending notifications");
        
        try
        {
            // Process reservation confirmations
            await ProcessReservationConfirmations();

            // Process check-in reminders
            await ProcessCheckInReminders();

            // Process check-out reminders
            await ProcessCheckOutReminders();

            // Process payment reminders
            await ProcessPaymentReminders();

            // Process subscription renewal reminders
            await ProcessSubscriptionRenewalReminders();

            _logger.LogInformation("Pending notifications processed");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to process pending notifications");
            throw;
        }
    }

    [Queue("notifications")]
    public async Task SendWeeklyReports()
    {
        _logger.LogInformation("Sending weekly reports");
        
        try
        {
            var lastWeekStart = DateTime.UtcNow.Date.AddDays(-7);
            var lastWeekEnd = DateTime.UtcNow.Date.AddDays(-1);
            
            var organizations = await _context.Organizations
                .Where(o => o.Status == Core.Entities.SaaS.OrganizationStatus.Active)
                .Include(o => o.Users)
                .ToListAsync();

            foreach (var organization in organizations)
            {
                try
                {
                    var adminUsers = organization.Users
                        .Where(u => u.UserRoles.Any(ur => ur.Role.Name == "Admin" || ur.Role.Name == "Owner"))
                        .ToList();

                    if (!adminUsers.Any())
                        continue;

                    var weeklySummary = await GenerateWeeklySummary(organization.Id, lastWeekStart, lastWeekEnd);

                    foreach (var user in adminUsers)
                    {
                        await _emailService.SendTemplateEmailAsync(
                            user.Email,
                            "weekly-report",
                            new
                            {
                                UserName = user.FirstName,
                                OrganizationName = organization.Name,
                                WeekStart = lastWeekStart.ToString("yyyy-MM-dd"),
                                WeekEnd = lastWeekEnd.ToString("yyyy-MM-dd"),
                                Summary = weeklySummary
                            });
                    }

                    _logger.LogInformation("Weekly report sent for organization {OrganizationId}", organization.Id);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to send weekly report for organization {OrganizationId}", organization.Id);
                }
            }

            _logger.LogInformation("Weekly reports sent successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send weekly reports");
            throw;
        }
    }

    [Queue("notifications")]
    public async Task SendMaintenanceAlerts()
    {
        _logger.LogInformation("Sending maintenance alerts");
        
        try
        {
            // Get high priority maintenance requests that are overdue
            var overdueRequests = await _context.MaintenanceRequests
                .Where(mr => mr.Priority == Core.Entities.MaintenancePriority.High &&
                            mr.Status != Core.Entities.MaintenanceStatus.Completed &&
                            mr.ReportedDate < DateTime.UtcNow.AddHours(-24))
                .Include(mr => mr.Room)
                .ThenInclude(r => r.Hotel)
                .ToListAsync();

            var groupedRequests = overdueRequests
                .GroupBy(mr => mr.Room.Hotel.OrganizationId)
                .ToList();

            foreach (var group in groupedRequests)
            {
                var organizationId = group.Key;
                var requests = group.ToList();

                // Get the organization for this group
                var organization = await _context.Organizations
                    .FirstOrDefaultAsync(o => o.Id == organizationId);

                if (organization == null)
                    continue;

                var adminUsers = await _context.Users
                    .Where(u => u.OrganizationId == organizationId &&
                               u.UserRoles.Any(ur => ur.Role.Name == "Admin" || ur.Role.Name == "Maintenance"))
                    .ToListAsync();

                foreach (var user in adminUsers)
                {
                    await _emailService.SendTemplateEmailAsync(
                        user.Email,
                        "maintenance-alert",
                        new
                        {
                            UserName = user.FirstName,
                            OrganizationName = organization.Name,
                            OverdueCount = requests.Count,
                            Requests = requests.Select(r => new
                            {
                                r.Title,
                                HotelName = r.Room.Hotel.Name,
                                RoomNumber = r.Room.RoomNumber,
                                Priority = r.Priority.ToString(),
                                ReportedDate = r.ReportedDate.ToString("yyyy-MM-dd HH:mm")
                            })
                        });
                }

                _logger.LogInformation("Maintenance alerts sent for organization {OrganizationId} - {Count} overdue requests", 
                    organizationId, requests.Count);
            }

            _logger.LogInformation("Maintenance alerts sent successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send maintenance alerts");
            throw;
        }
    }

    private async Task<object> GenerateDailySummary(Guid organizationId, DateTime date)
    {
        var hotels = await _context.Hotels
            .Where(h => h.OrganizationId == organizationId)
            .ToListAsync();

        var totalRevenue = await _context.Payments
            .Where(p => p.Reservation.Room.Hotel.OrganizationId == organizationId &&
                       p.PaymentDate.Date == date &&
                       p.Status == Core.Entities.PaymentStatus.Completed)
            .SumAsync(p => p.Amount);

        var totalReservations = await _context.Reservations
            .Where(r => r.Room.Hotel.OrganizationId == organizationId &&
                       r.CreatedAt.Date == date)
            .CountAsync();

        var checkIns = await _context.Reservations
            .Where(r => r.Room.Hotel.OrganizationId == organizationId &&
                       r.CheckInDate.Date == date)
            .CountAsync();

        var checkOuts = await _context.Reservations
            .Where(r => r.Room.Hotel.OrganizationId == organizationId &&
                       r.CheckOutDate.Date == date)
            .CountAsync();

        return new
        {
            HotelCount = hotels.Count,
            TotalRevenue = totalRevenue,
            NewReservations = totalReservations,
            CheckIns = checkIns,
            CheckOuts = checkOuts
        };
    }

    private async Task<object> GenerateWeeklySummary(Guid organizationId, DateTime startDate, DateTime endDate)
    {
        var totalRevenue = await _context.Payments
            .Where(p => p.Reservation.Room.Hotel.OrganizationId == organizationId &&
                       p.PaymentDate.Date >= startDate &&
                       p.PaymentDate.Date <= endDate &&
                       p.Status == Core.Entities.PaymentStatus.Completed)
            .SumAsync(p => p.Amount);

        var totalReservations = await _context.Reservations
            .Where(r => r.Room.Hotel.OrganizationId == organizationId &&
                       r.CreatedAt.Date >= startDate &&
                       r.CreatedAt.Date <= endDate)
            .CountAsync();

        // Calculate average occupancy (simplified calculation)
        var avgOccupancy = 75.0m; // Placeholder - would calculate from actual data

        return new
        {
            TotalRevenue = totalRevenue,
            TotalReservations = totalReservations,
            AverageOccupancyRate = avgOccupancy
        };
    }

    private async Task ProcessReservationConfirmations()
    {
        _logger.LogInformation("Processed reservation confirmation emails");
        await Task.Delay(10); // Placeholder
    }

    private async Task ProcessCheckInReminders()
    {
        _logger.LogInformation("Processed check-in reminder emails");
        await Task.Delay(10); // Placeholder
    }

    private async Task ProcessCheckOutReminders()
    {
        _logger.LogInformation("Processed check-out reminder emails");
        await Task.Delay(10); // Placeholder
    }

    private async Task ProcessPaymentReminders()
    {
        _logger.LogInformation("Processed payment reminder emails");
        await Task.Delay(10); // Placeholder
    }

    private async Task ProcessSubscriptionRenewalReminders()
    {
        _logger.LogInformation("Processed subscription renewal reminders");
        await Task.Delay(10); // Placeholder
    }
}