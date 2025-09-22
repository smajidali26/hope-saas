using Hope.Application.Common.Interfaces.SaaS;
using Hope.Core.Entities;
using Hope.Core.Entities.SaaS;
using Hope.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hope.Infrastructure.Services.SaaS;

public class OrganizationService : BaseAggregateService<Organization>, IOrganizationService
{
    private readonly ILogger<OrganizationService> _logger;

    public OrganizationService(HopeDbContext context, ILogger<OrganizationService> logger) : base(context)
    {
        _logger = logger;
    }

    public override async Task<Organization?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Organizations
            .Include(o => o.Users)
            .Include(o => o.Subscriptions)
            .Include(o => o.CurrentSubscription)
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);
    }

    public async Task<Organization?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        return await _context.Organizations
            .FirstOrDefaultAsync(o => o.Name == name, cancellationToken);
    }

    public override async Task<IEnumerable<Organization>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Organizations
            .Include(o => o.CurrentSubscription)
            .OrderBy(o => o.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Organization>> GetActiveOrganizationsAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Organizations
            .Where(o => o.Status == OrganizationStatus.Active)
            .Include(o => o.CurrentSubscription)
            .ToListAsync(cancellationToken);
    }

    public async Task<Organization> CreateWithDefaultsAsync(Organization organization, CancellationToken cancellationToken = default)
    {
        // Set default values
        organization.Status = OrganizationStatus.PendingActivation;
        organization.TrialEndDate = DateTime.UtcNow.AddDays(14); // 14-day trial
        organization.Currency = "USD";
        organization.Language = "en-US";
        organization.TimeZone = "UTC";

        return await CreateAsync(organization, cancellationToken);
    }

    public override async Task<Organization> CreateAsync(Organization organization, CancellationToken cancellationToken = default)
    {
        var result = await base.CreateAsync(organization, cancellationToken);

        _logger.LogInformation("Created organization {OrganizationName} with ID {OrganizationId}",
            organization.Name, organization.Id);

        return result;
    }

    public override async Task<Organization> UpdateAsync(Organization organization, CancellationToken cancellationToken = default)
    {
        var result = await base.UpdateAsync(organization, cancellationToken);

        _logger.LogInformation("Updated organization {OrganizationName} with ID {OrganizationId}",
            organization.Name, organization.Id);

        return result;
    }

    public override async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await base.DeleteAsync(id, cancellationToken);

        _logger.LogInformation("Deleted organization {OrganizationId}", id);
    }

    public override async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Organizations.AnyAsync(o => o.Id == id, cancellationToken);
    }

    public async Task<bool> IsNameUniqueAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var query = _context.Organizations.Where(o => o.Name == name);
        if (excludeId.HasValue)
            query = query.Where(o => o.Id != excludeId.Value);

        return !await query.AnyAsync(cancellationToken);
    }

    public async Task<bool> IsTrialActiveAsync(Guid organizationId, CancellationToken cancellationToken = default)
    {
        var organization = await GetByIdAsync(organizationId, cancellationToken);
        return organization?.Status == OrganizationStatus.PendingActivation &&
               organization.TrialEndDate > DateTime.UtcNow;
    }
}