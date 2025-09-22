using Hangfire;
using Microsoft.Extensions.Logging;
using Hope.Infrastructure.Data;
using Hope.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Hope.Infrastructure.Jobs;

/// <summary>
/// Hangfire background jobs for subscription management
/// </summary>
public class SubscriptionJobs
{
    private readonly HopeDbContext _context;
    private readonly IEmailService _emailService;
    private readonly ILogger<SubscriptionJobs> _logger;

    public SubscriptionJobs(
        HopeDbContext context, 
        IEmailService emailService,
        ILogger<SubscriptionJobs> logger)
    {
        _context = context;
        _emailService = emailService;
        _logger = logger;
    }

    [Queue("billing")]
    public async Task ProcessSubscriptionBilling()
    {
        _logger.LogInformation("Processing subscription billing");
        
        try
        {
            var today = DateTime.UtcNow.Date;
            var subscriptionsToProcess = await _context.Subscriptions
                .Where(s => s.Status == Core.Entities.SaaS.SubscriptionStatus.Active && 
                           s.NextBillingDate.HasValue && s.NextBillingDate.Value.Date <= today)
                .Include(s => s.Organization)
                .Include(s => s.SubscriptionPlan)
                .ToListAsync();

            foreach (var subscription in subscriptionsToProcess)
            {
                try
                {
                    _logger.LogInformation("Processing billing for subscription {SubscriptionId}", subscription.Id);
                    
                    // Create invoice for the subscription
                    await CreateInvoiceForSubscription(subscription);
                    
                    // Update next billing date based on billing period
                    if (subscription.NextBillingDate.HasValue)
                    {
                        subscription.NextBillingDate = subscription.BillingPeriod switch
                        {
                            Core.Entities.SaaS.BillingPeriod.Monthly => subscription.NextBillingDate.Value.AddMonths(1),
                            Core.Entities.SaaS.BillingPeriod.Quarterly => subscription.NextBillingDate.Value.AddMonths(3),
                            Core.Entities.SaaS.BillingPeriod.SemiAnnually => subscription.NextBillingDate.Value.AddMonths(6),
                            Core.Entities.SaaS.BillingPeriod.Annually => subscription.NextBillingDate.Value.AddYears(1),
                            _ => subscription.NextBillingDate.Value.AddMonths(1)
                        };
                    }

                    // Send billing notification
                    await SendBillingNotification(subscription);
                    
                    _logger.LogInformation("Successfully processed billing for subscription {SubscriptionId}", subscription.Id);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to process billing for subscription {SubscriptionId}", subscription.Id);
                    
                    // Mark subscription as past due if billing fails
                    subscription.Status = Core.Entities.SaaS.SubscriptionStatus.PastDue;
                }
            }

            if (subscriptionsToProcess.Any())
            {
                await _context.SaveChangesAsync();
                _logger.LogInformation("Processed billing for {Count} subscriptions", subscriptionsToProcess.Count);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to process subscription billing");
            throw;
        }
    }

    [Queue("billing")]
    public async Task CheckTrialExpirations()
    {
        _logger.LogInformation("Checking trial expirations");
        
        try
        {
            var today = DateTime.UtcNow.Date;
            
            // Check organizations with expiring trials
            var expiringTrials = await _context.Organizations
                .Where(o => o.TrialEndDate.HasValue && 
                           o.TrialEndDate.Value.Date <= today &&
                           o.Status == Core.Entities.SaaS.OrganizationStatus.Active)
                .Include(o => o.Users.Where(u => u.UserRoles.Any(ur => ur.Role.Name == "Owner" || ur.Role.Name == "Admin")))
                .ToListAsync();

            foreach (var org in expiringTrials)
            {
                try
                {
                    // Check if organization has an active subscription
                    var hasActiveSubscription = await _context.Subscriptions
                        .AnyAsync(s => s.OrganizationId == org.Id && 
                                      s.Status == Core.Entities.SaaS.SubscriptionStatus.Active);

                    if (!hasActiveSubscription)
                    {
                        // Trial expired without active subscription - suspend the organization
                        org.Status = Core.Entities.SaaS.OrganizationStatus.Suspended;
                        
                        // Send trial expiration notification
                        await SendTrialExpirationNotification(org);
                        
                        _logger.LogInformation("Trial expired for organization {OrganizationId} - organization suspended", org.Id);
                    }
                    else
                    {
                        _logger.LogInformation("Trial expired for organization {OrganizationId} but has active subscription", org.Id);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to process trial expiration for organization {OrganizationId}", org.Id);
                }
            }

            if (expiringTrials.Any())
            {
                await _context.SaveChangesAsync();
            }
            
            _logger.LogInformation("Checked {Count} trial expirations", expiringTrials.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to check trial expirations");
            throw;
        }
    }

    [Queue("billing")]
    public async Task ProcessFailedPayments()
    {
        _logger.LogInformation("Processing failed payments");
        
        try
        {
            // Get subscriptions that are past due
            var pastDueSubscriptions = await _context.Subscriptions
                .Where(s => s.Status == Core.Entities.SaaS.SubscriptionStatus.PastDue)
                .Include(s => s.Organization)
                .Include(s => s.SubscriptionPlan)
                .ToListAsync();

            foreach (var subscription in pastDueSubscriptions)
            {
                try
                {
                    // Check how long the subscription has been past due
                    if (subscription.NextBillingDate.HasValue)
                    {
                        var daysPastDue = (DateTime.UtcNow.Date - subscription.NextBillingDate.Value.Date).Days;

                        if (daysPastDue >= 30) // Suspend after 30 days
                        {
                            subscription.Status = Core.Entities.SaaS.SubscriptionStatus.Suspended;
                            subscription.Organization.Status = Core.Entities.SaaS.OrganizationStatus.Suspended;
                            
                            await SendSubscriptionSuspendedNotification(subscription);
                            
                            _logger.LogInformation("Suspended subscription {SubscriptionId} after {Days} days past due", 
                                subscription.Id, daysPastDue);
                        }
                        else if (daysPastDue >= 7) // Send reminder after 7 days
                        {
                            await SendPaymentReminderNotification(subscription);
                            
                            _logger.LogInformation("Sent payment reminder for subscription {SubscriptionId}", subscription.Id);
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to process failed payment for subscription {SubscriptionId}", subscription.Id);
                }
            }

            if (pastDueSubscriptions.Any())
            {
                await _context.SaveChangesAsync();
            }

            _logger.LogInformation("Processed {Count} failed payments", pastDueSubscriptions.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to process failed payments");
            throw;
        }
    }

    [Queue("billing")]
    public async Task UpdateUsageMetrics()
    {
        _logger.LogInformation("Updating usage metrics");
        
        try
        {
            var subscriptions = await _context.Subscriptions
                .Where(s => s.Status == Core.Entities.SaaS.SubscriptionStatus.Active ||
                           s.Status == Core.Entities.SaaS.SubscriptionStatus.Trial)
                .Include(s => s.Organization)
                .ToListAsync();

            foreach (var subscription in subscriptions)
            {
                try
                {
                    // Update current usage counts
                    var hotelCount = await _context.Hotels
                        .Where(h => h.OrganizationId == subscription.OrganizationId && !h.IsDeleted)
                        .CountAsync();

                    var userCount = await _context.Users
                        .Where(u => u.OrganizationId == subscription.OrganizationId && 
                                   u.Status != Core.Entities.SaaS.UserStatus.Inactive)
                        .CountAsync();

                    var roomCount = await _context.Rooms
                        .Where(r => r.Hotel.OrganizationId == subscription.OrganizationId && !r.IsDeleted)
                        .CountAsync();

                    // Update subscription usage
                    subscription.CurrentHotelCount = hotelCount;
                    subscription.CurrentUserCount = userCount;
                    subscription.CurrentRoomCount = roomCount;

                    // Create usage records for billing
                    var today = DateTime.UtcNow.Date;
                    var existingRecord = await _context.UsageRecords
                        .FirstOrDefaultAsync(ur => ur.SubscriptionId == subscription.Id && 
                                                  ur.RecordedAt.Date == today &&
                                                  ur.MetricName == "daily_snapshot");

                    if (existingRecord == null)
                    {
                        var usageRecord = new Core.Entities.SaaS.UsageRecord
                        {
                            SubscriptionId = subscription.Id,
                            MetricName = "daily_snapshot",
                            Quantity = 1, // Daily snapshot
                            RecordedAt = DateTime.UtcNow,
                            Metadata = System.Text.Json.JsonSerializer.Serialize(new
                            {
                                HotelCount = hotelCount,
                                UserCount = userCount,
                                RoomCount = roomCount
                            }),
                            CreatedAt = DateTime.UtcNow,
                            UpdatedAt = DateTime.UtcNow
                        };

                        _context.UsageRecords.Add(usageRecord);
                    }

                    _logger.LogInformation("Updated usage metrics for subscription {SubscriptionId}: {Hotels} hotels, {Users} users, {Rooms} rooms", 
                        subscription.Id, hotelCount, userCount, roomCount);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to update usage metrics for subscription {SubscriptionId}", subscription.Id);
                }
            }

            await _context.SaveChangesAsync();
            _logger.LogInformation("Updated usage metrics for {Count} subscriptions", subscriptions.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update usage metrics");
            throw;
        }
    }

    private async Task CreateInvoiceForSubscription(Core.Entities.SaaS.Subscription subscription)
    {
        var invoice = new Core.Entities.SaaS.Invoice
        {
            OrganizationId = subscription.OrganizationId,
            SubscriptionId = subscription.Id,
            InvoiceNumber = GenerateInvoiceNumber(),
            Status = Core.Entities.SaaS.InvoiceStatus.Pending,
            IssueDate = DateTime.UtcNow.Date,
            DueDate = DateTime.UtcNow.AddDays(30).Date,
            SubTotal = subscription.Amount,
            TaxAmount = subscription.Amount * 0.1m, // 10% tax
            TotalAmount = subscription.Amount * 1.1m,
            Currency = subscription.Currency,
            BillingPeriodStart = subscription.NextBillingDate ?? DateTime.UtcNow.Date,
            BillingPeriodEnd = subscription.BillingPeriod switch
            {
                Core.Entities.SaaS.BillingPeriod.Monthly => (subscription.NextBillingDate ?? DateTime.UtcNow).AddMonths(1).Date,
                Core.Entities.SaaS.BillingPeriod.Quarterly => (subscription.NextBillingDate ?? DateTime.UtcNow).AddMonths(3).Date,
                Core.Entities.SaaS.BillingPeriod.SemiAnnually => (subscription.NextBillingDate ?? DateTime.UtcNow).AddMonths(6).Date,
                Core.Entities.SaaS.BillingPeriod.Annually => (subscription.NextBillingDate ?? DateTime.UtcNow).AddYears(1).Date,
                _ => (subscription.NextBillingDate ?? DateTime.UtcNow).AddMonths(1).Date
            },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Invoices.Add(invoice);

        // Add line item
        var lineItem = new Core.Entities.SaaS.InvoiceLineItem
        {
            InvoiceId = invoice.Id,
            Description = $"{subscription.SubscriptionPlan.Name} - {subscription.BillingPeriod}",
            Quantity = 1,
            UnitPrice = subscription.Amount,
            TotalPrice = subscription.Amount,
            PeriodStart = subscription.NextBillingDate,
            PeriodEnd = subscription.BillingPeriod switch
            {
                Core.Entities.SaaS.BillingPeriod.Monthly => subscription.NextBillingDate?.AddMonths(1),
                Core.Entities.SaaS.BillingPeriod.Quarterly => subscription.NextBillingDate?.AddMonths(3),
                Core.Entities.SaaS.BillingPeriod.SemiAnnually => subscription.NextBillingDate?.AddMonths(6),
                Core.Entities.SaaS.BillingPeriod.Annually => subscription.NextBillingDate?.AddYears(1),
                _ => subscription.NextBillingDate?.AddMonths(1)
            },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.InvoiceLineItems.Add(lineItem);
    }

    private async Task SendBillingNotification(Core.Entities.SaaS.Subscription subscription)
    {
        var adminUsers = await _context.Users
            .Where(u => u.OrganizationId == subscription.OrganizationId &&
                       u.UserRoles.Any(ur => ur.Role.Name == "Owner" || ur.Role.Name == "Admin"))
            .ToListAsync();

        foreach (var user in adminUsers)
        {
            await _emailService.SendTemplateEmailAsync(
                user.Email,
                "subscription-billing",
                new
                {
                    UserName = user.FirstName,
                    OrganizationName = subscription.Organization.Name,
                    PlanName = subscription.SubscriptionPlan.Name,
                    Amount = subscription.Amount,
                    Currency = subscription.Currency,
                    NextBillingDate = subscription.NextBillingDate?.ToString("yyyy-MM-dd") ?? "N/A"
                });
        }
    }

    private async Task SendTrialExpirationNotification(Core.Entities.SaaS.Organization organization)
    {
        var adminUsers = organization.Users
            .Where(u => u.UserRoles.Any(ur => ur.Role.Name == "Owner" || ur.Role.Name == "Admin"))
            .ToList();

        foreach (var user in adminUsers)
        {
            await _emailService.SendTemplateEmailAsync(
                user.Email,
                "trial-expired",
                new
                {
                    UserName = user.FirstName,
                    OrganizationName = organization.Name,
                    TrialEndDate = organization.TrialEndDate?.ToString("yyyy-MM-dd") ?? "N/A"
                });
        }
    }

    private async Task SendSubscriptionSuspendedNotification(Core.Entities.SaaS.Subscription subscription)
    {
        var adminUsers = await _context.Users
            .Where(u => u.OrganizationId == subscription.OrganizationId &&
                       u.UserRoles.Any(ur => ur.Role.Name == "Owner" || ur.Role.Name == "Admin"))
            .ToListAsync();

        foreach (var user in adminUsers)
        {
            await _emailService.SendTemplateEmailAsync(
                user.Email,
                "subscription-suspended",
                new
                {
                    UserName = user.FirstName,
                    OrganizationName = subscription.Organization.Name,
                    PlanName = subscription.SubscriptionPlan.Name
                });
        }
    }

    private async Task SendPaymentReminderNotification(Core.Entities.SaaS.Subscription subscription)
    {
        var adminUsers = await _context.Users
            .Where(u => u.OrganizationId == subscription.OrganizationId &&
                       u.UserRoles.Any(ur => ur.Role.Name == "Owner" || ur.Role.Name == "Admin"))
            .ToListAsync();

        foreach (var user in adminUsers)
        {
            await _emailService.SendTemplateEmailAsync(
                user.Email,
                "payment-reminder",
                new
                {
                    UserName = user.FirstName,
                    OrganizationName = subscription.Organization.Name,
                    Amount = subscription.Amount,
                    Currency = subscription.Currency,
                    DaysPastDue = subscription.NextBillingDate.HasValue ? 
                        (DateTime.UtcNow.Date - subscription.NextBillingDate.Value.Date).Days : 0
                });
        }
    }

    private static string GenerateInvoiceNumber()
    {
        var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
        var random = new Random().Next(1000, 9999);
        return $"INV-{timestamp}-{random}";
    }
}