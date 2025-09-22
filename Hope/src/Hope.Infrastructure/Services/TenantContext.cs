using Microsoft.AspNetCore.Http;
using Hope.Application.Common.Interfaces;
using System.Security.Claims;

namespace Hope.Infrastructure.Services;

/// <summary>
/// Tenant context implementation for multi-tenant data isolation
/// </summary>
public class TenantContext : ITenantContext
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private Guid? _organizationId;
    private string? _organizationName;

    public TenantContext(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid? OrganizationId => _organizationId ?? GetOrganizationIdFromClaims();

    public string? OrganizationName => _organizationName ?? GetOrganizationNameFromClaims();

    public bool HasTenant => OrganizationId.HasValue;

    public Guid? UserId => GetUserIdFromClaims();

    public string? UserEmail => GetClaimValue(ClaimTypes.Email);

    public string? UserName => GetClaimValue(ClaimTypes.Name);

    public bool IsAuthenticated => _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated == true;

    public IEnumerable<string> UserRoles => GetClaimValues(ClaimTypes.Role);

    public void SetTenant(Guid organizationId, string? organizationName = null)
    {
        _organizationId = organizationId;
        _organizationName = organizationName;
    }

    public void ClearTenant()
    {
        _organizationId = null;
        _organizationName = null;
    }

    public bool HasAccessToOrganization(Guid organizationId)
    {
        return OrganizationId == organizationId || IsSystemAdmin();
    }

    public bool HasRole(string role)
    {
        return UserRoles.Contains(role, StringComparer.OrdinalIgnoreCase);
    }

    public bool HasAnyRole(params string[] roles)
    {
        return roles.Any(role => HasRole(role));
    }

    public string? GetClaimValue(string claimType)
    {
        return _httpContextAccessor.HttpContext?.User?.FindFirst(claimType)?.Value;
    }

    public IEnumerable<string> GetClaimValues(string claimType)
    {
        return _httpContextAccessor.HttpContext?.User?.FindAll(claimType)?.Select(c => c.Value) ?? Array.Empty<string>();
    }

    public async Task ExecuteInTenantContextAsync(Guid organizationId, Func<Task> action, string? organizationName = null)
    {
        var originalOrgId = _organizationId;
        var originalOrgName = _organizationName;

        try
        {
            SetTenant(organizationId, organizationName);
            await action();
        }
        finally
        {
            _organizationId = originalOrgId;
            _organizationName = originalOrgName;
        }
    }

    public async Task<T> ExecuteInTenantContextAsync<T>(Guid organizationId, Func<Task<T>> func, string? organizationName = null)
    {
        var originalOrgId = _organizationId;
        var originalOrgName = _organizationName;

        try
        {
            SetTenant(organizationId, organizationName);
            return await func();
        }
        finally
        {
            _organizationId = originalOrgId;
            _organizationName = originalOrgName;
        }
    }

    private Guid? GetOrganizationIdFromClaims()
    {
        var orgIdClaim = GetClaimValue("OrganizationId") ?? GetClaimValue("org_id");
        return Guid.TryParse(orgIdClaim, out var orgId) ? orgId : null;
    }

    private string? GetOrganizationNameFromClaims()
    {
        return GetClaimValue("OrganizationName") ?? GetClaimValue("org_name");
    }

    private Guid? GetUserIdFromClaims()
    {
        var userIdClaim = GetClaimValue(ClaimTypes.NameIdentifier) ?? GetClaimValue("sub");
        return Guid.TryParse(userIdClaim, out var userId) ? userId : null;
    }

    private bool IsSystemAdmin()
    {
        return HasRole("SystemAdmin") || HasRole("SuperAdmin");
    }
}