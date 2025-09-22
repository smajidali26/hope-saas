using Hope.Application.Common.Interfaces;
using Hope.Core.Common;
using Hope.Infrastructure.Data;

namespace Hope.Infrastructure.Services;

/// <summary>
/// Base service implementation for aggregate root entities
/// </summary>
/// <typeparam name="T">Entity type that implements IAggregateRoot</typeparam>
public abstract class BaseAggregateService<T> : BaseService<T>, IService<T> 
    where T : AuditableEntity, IAggregateRoot
{
    protected BaseAggregateService(HopeDbContext context) : base(context)
    {
    }

    // Additional aggregate-specific functionality can be added here
    // For example, domain event handling
    
    public override async Task<T> CreateAsync(T entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        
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