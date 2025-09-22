using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace Hope.Infrastructure.Extensions;

public static class QueryableExtensions
{
    /// <summary>
    /// Safely checks if any records exist, ignoring global query filters.
    /// Useful for seeding and administrative operations.
    /// </summary>
    public static bool SafeAny<T>(this DbSet<T> dbSet) where T : class
    {
        return dbSet.IgnoreQueryFilters().Any();
    }

    /// <summary>
    /// Safely checks if any records exist with a condition, ignoring global query filters.
    /// </summary>
    public static bool SafeAny<T>(this DbSet<T> dbSet, Expression<Func<T, bool>> predicate) where T : class
    {
        return dbSet.IgnoreQueryFilters().Any(predicate);
    }

    /// <summary>
    /// Safely counts records, ignoring global query filters.
    /// </summary>
    public static int SafeCount<T>(this DbSet<T> dbSet) where T : class
    {
        return dbSet.IgnoreQueryFilters().Count();
    }

    /// <summary>
    /// Gets all records including soft-deleted ones.
    /// </summary>
    public static IQueryable<T> IncludeDeleted<T>(this DbSet<T> dbSet) where T : class
    {
        return dbSet.IgnoreQueryFilters();
    }

    /// <summary>
    /// Executes a query in a specific tenant context.
    /// </summary>
    public static IQueryable<T> ForTenant<T>(this DbSet<T> dbSet, Guid organizationId) 
        where T : class
    {
        // This would require additional logic to temporarily set tenant context
        // or use raw SQL for cross-tenant queries
        return dbSet.IgnoreQueryFilters()
                   .Where(e => EF.Property<Guid>(e, "OrganizationId") == organizationId);
    }
}