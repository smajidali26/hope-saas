using Hope.Application.Common.Interfaces;
using Hope.Core.Common;
using Hope.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Hope.Infrastructure.Services;

/// <summary>
/// Base service implementation for tenant-aware entities
/// </summary>
/// <typeparam name="T">Entity type that inherits from TenantAuditableEntity</typeparam>
public abstract class BaseTenantService<T> : ITenantEntityService<T> where T : TenantAuditableEntity
{
    protected readonly HopeDbContext _context;
    protected readonly DbSet<T> _dbSet;
    protected readonly ITenantContext _tenantContext;

    protected BaseTenantService(HopeDbContext context, ITenantContext tenantContext)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _dbSet = context.Set<T>();
        _tenantContext = tenantContext;
    }

    public virtual async Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbSet.FindAsync([id], cancellationToken);
    }

    public virtual async Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet.ToListAsync(cancellationToken);
    }

    public virtual async Task<IEnumerable<T>> GetByOrganizationIdAsync(Guid organizationId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(e => e.OrganizationId == organizationId)
            .ToListAsync(cancellationToken);
    }

    public virtual async Task<int> GetCountByOrganizationIdAsync(Guid organizationId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .CountAsync(e => e.OrganizationId == organizationId, cancellationToken);
    }

    public virtual async Task<T> CreateAsync(T entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        
        // Ensure tenant context is set
        if (_tenantContext.HasTenant)
        {
            entity.OrganizationId = _tenantContext.OrganizationId!.Value;
        }
        
        var entityEntry = await _dbSet.AddAsync(entity, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        
        return entityEntry.Entity;
    }

    public virtual async Task<T> UpdateAsync(T entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        
        _dbSet.Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
        
        return entity;
    }

    public virtual async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await GetByIdAsync(id, cancellationToken);
        if (entity != null)
        {
            _dbSet.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public virtual async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(e => e.Id == id, cancellationToken);
    }
}

/// <summary>
/// Base service implementation for tenant-aware aggregate root entities
/// </summary>
/// <typeparam name="T">Entity type that implements IAggregateRoot and inherits from TenantAuditableEntity</typeparam>
public abstract class BaseTenantAggregateService<T> : BaseTenantService<T>, ITenantService<T> 
    where T : TenantAuditableEntity, IAggregateRoot
{
    protected BaseTenantAggregateService(HopeDbContext context, ITenantContext tenantContext) : base(context, tenantContext)
    {
    }

    public override async Task<T> CreateAsync(T entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        
        // Ensure tenant context is set
        if (_tenantContext.HasTenant)
        {
            entity.OrganizationId = _tenantContext.OrganizationId!.Value;
        }

        var entityEntry = await _dbSet.AddAsync(entity, cancellationToken);
        
        // Handle domain events before saving
        var domainEvents = entity.DomainEvents.ToList();
        
        await _context.SaveChangesAsync(cancellationToken);
        
        // Clear domain events after successful save
        entity.ClearDomainEvents();
        
        // TODO: Publish domain events to event bus
        
        return entityEntry.Entity;
    }

    public override async Task<T> UpdateAsync(T entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        
        _dbSet.Update(entity);
        
        // Handle domain events before saving
        var domainEvents = entity.DomainEvents.ToList();
        
        await _context.SaveChangesAsync(cancellationToken);
        
        // Clear domain events after successful save
        entity.ClearDomainEvents();
        
        // TODO: Publish domain events to event bus
        
        return entity;
    }
}