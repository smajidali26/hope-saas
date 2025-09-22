namespace Hope.Application.Common.Interfaces;

/// <summary>
/// Tenant context interface for multi-tenant data isolation
/// </summary>
public interface ITenantContext
{
    /// <summary>
    /// Gets the current organization ID for the tenant
    /// </summary>
    Guid? OrganizationId { get; }

    /// <summary>
    /// Gets the current organization name for the tenant
    /// </summary>
    string? OrganizationName { get; }

    /// <summary>
    /// Indicates whether the current context has a valid tenant
    /// </summary>
    bool HasTenant { get; }

    /// <summary>
    /// Gets the current user ID
    /// </summary>
    Guid? UserId { get; }

    /// <summary>
    /// Gets the current user email
    /// </summary>
    string? UserEmail { get; }

    /// <summary>
    /// Gets the current user name
    /// </summary>
    string? UserName { get; }

    /// <summary>
    /// Indicates whether the current user is authenticated
    /// </summary>
    bool IsAuthenticated { get; }

    /// <summary>
    /// Gets all user roles
    /// </summary>
    IEnumerable<string> UserRoles { get; }

    /// <summary>
    /// Sets the tenant context manually (useful for background services)
    /// </summary>
    void SetTenant(Guid organizationId, string? organizationName = null);

    /// <summary>
    /// Clears the current tenant context
    /// </summary>
    void ClearTenant();

    /// <summary>
    /// Validates that the current user has access to the specified organization
    /// </summary>
    bool HasAccessToOrganization(Guid organizationId);

    /// <summary>
    /// Checks if the current user has a specific role
    /// </summary>
    bool HasRole(string role);

    /// <summary>
    /// Checks if the current user has any of the specified roles
    /// </summary>
    bool HasAnyRole(params string[] roles);

    /// <summary>
    /// Gets a claim value by type
    /// </summary>
    string? GetClaimValue(string claimType);

    /// <summary>
    /// Gets all claims of a specific type
    /// </summary>
    IEnumerable<string> GetClaimValues(string claimType);

    /// <summary>
    /// Executes an action in the context of a specific tenant
    /// </summary>
    Task ExecuteInTenantContextAsync(Guid organizationId, Func<Task> action, string? organizationName = null);

    /// <summary>
    /// Executes a function in the context of a specific tenant
    /// </summary>
    Task<T> ExecuteInTenantContextAsync<T>(Guid organizationId, Func<Task<T>> func, string? organizationName = null);
}

/// <summary>
/// Service for resolving tenant information from request context
/// </summary>
public interface ITenantResolver
{
    Task<Guid?> ResolveOrganizationIdAsync(string? tenantIdentifier, CancellationToken cancellationToken = default);
    Task<string?> ResolveTenantIdentifierAsync(Guid organizationId, CancellationToken cancellationToken = default);
}