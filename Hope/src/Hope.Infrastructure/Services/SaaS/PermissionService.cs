using Hope.Application.Common.Interfaces.SaaS;
using Hope.Core.Entities.SaaS;
using Hope.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hope.Infrastructure.Services.SaaS;

/// <summary>
/// Permission service implementation for authorization management
/// </summary>
public class PermissionService : BaseService<Permission>, IPermissionService
{
    private readonly ILogger<PermissionService> _logger;

    public PermissionService(HopeDbContext context, ILogger<PermissionService> logger) : base(context)
    {
        _logger = logger;
    }

    public async Task<Permission?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name, nameof(name));

        return await _dbSet
            .FirstOrDefaultAsync(p => p.Name == name, cancellationToken);
    }

    public async Task<IEnumerable<Permission>> GetByCategoryAsync(string category, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(category, nameof(category));

        return await _dbSet
            .Where(p => p.Category == category)
            .OrderBy(p => p.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> IsNameUniqueAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name, nameof(name));

        var query = _dbSet.Where(p => p.Name == name);
        if (excludeId.HasValue)
            query = query.Where(p => p.Id != excludeId.Value);

        return !await query.AnyAsync(cancellationToken);
    }

    public async Task<IEnumerable<string>> GetCategoriesAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(p => !string.IsNullOrEmpty(p.Category))
            .Select(p => p.Category)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Permission>> GetUserPermissionsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        // Get permissions from user roles
        var rolePermissions = await _context.UserRoles
            .Where(ur => ur.UserId == userId)
            .SelectMany(ur => ur.Role.RolePermissions)
            .Select(rp => rp.Permission)
            .ToListAsync(cancellationToken);

        // Get direct user permissions
        var directPermissions = await _context.UserPermissions
            .Where(up => up.UserId == userId && up.IsGranted && 
                        (up.ExpiresAt == null || up.ExpiresAt > DateTime.UtcNow))
            .Select(up => up.Permission)
            .ToListAsync(cancellationToken);

        // Combine and remove duplicates
        var allPermissions = rolePermissions.Concat(directPermissions)
            .GroupBy(p => p.Id)
            .Select(g => g.First())
            .OrderBy(p => p.Category)
            .ThenBy(p => p.Name)
            .ToList();

        return allPermissions;
    }

    public async Task<bool> UserHasPermissionAsync(Guid userId, string permissionName, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(permissionName, nameof(permissionName));

        // Check role-based permissions
        var hasRolePermission = await _context.UserRoles
            .Where(ur => ur.UserId == userId)
            .AnyAsync(ur => ur.Role.RolePermissions.Any(rp => rp.Permission.Name == permissionName), 
                     cancellationToken);

        if (hasRolePermission)
            return true;

        // Check direct user permissions
        var hasDirectPermission = await _context.UserPermissions
            .Where(up => up.UserId == userId && up.Permission.Name == permissionName && up.IsGranted &&
                        (up.ExpiresAt == null || up.ExpiresAt > DateTime.UtcNow))
            .AnyAsync(cancellationToken);

        return hasDirectPermission;
    }

    public override async Task<Permission> CreateAsync(Permission permission, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(permission);

        // Validate name uniqueness
        if (!await IsNameUniqueAsync(permission.Name, cancellationToken: cancellationToken))
        {
            throw new InvalidOperationException($"Permission with name '{permission.Name}' already exists");
        }

        var result = await base.CreateAsync(permission, cancellationToken);

        _logger.LogInformation("Created permission {PermissionName} with ID {PermissionId}", 
            permission.Name, permission.Id);

        return result;
    }

    public override async Task<Permission> UpdateAsync(Permission permission, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(permission);

        // Validate name uniqueness
        if (!await IsNameUniqueAsync(permission.Name, permission.Id, cancellationToken))
        {
            throw new InvalidOperationException($"Permission with name '{permission.Name}' already exists");
        }

        var result = await base.UpdateAsync(permission, cancellationToken);

        _logger.LogInformation("Updated permission {PermissionName} with ID {PermissionId}", 
            permission.Name, permission.Id);

        return result;
    }

    public override async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await base.DeleteAsync(id, cancellationToken);

        _logger.LogInformation("Deleted permission {PermissionId}", id);
    }
}