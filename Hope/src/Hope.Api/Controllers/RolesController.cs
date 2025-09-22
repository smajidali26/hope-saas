using Hope.Application.Common.Interfaces.SaaS;
using Hope.Application.Common.Interfaces;
using Hope.Core.Entities.SaaS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Hope.Api.Controllers;

/// <summary>
/// API controller for role-based access control (RBAC)
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RolesController : ControllerBase
{
    private readonly IRoleService _roleService;
    private readonly IPermissionService _permissionService;
    private readonly ILogger<RolesController> _logger;

    /// <summary>
    /// Initializes a new instance of the RolesController
    /// </summary>
    /// <param name="roleService">Role service</param>
    /// <param name="permissionService">Permission service</param>
    /// <param name="logger">Logger</param>
    public RolesController(
        IRoleService roleService,
        IPermissionService permissionService,
        ILogger<RolesController> logger)
    {
        _roleService = roleService;
        _permissionService = permissionService;
        _logger = logger;
    }

    /// <summary>
    /// Get all roles
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<object>>> GetRoles()
    {
        try
        {
            var roles = await _roleService.GetAllAsync();
            return Ok(roles.Select(r => new
            {
                r.Id,
                r.Name,
                r.DisplayName,
                r.Description,
                r.IsSystemRole,
                r.IsActive
            }));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving roles");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Get role by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<object>> GetRole(Guid id)
    {
        try
        {
            var role = await _roleService.GetByIdAsync(id);
            if (role == null)
                return NotFound("Role not found");

            return Ok(new
            {
                role.Id,
                role.Name,
                role.DisplayName,
                role.Description,
                role.IsSystemRole,
                role.IsActive
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving role {RoleId}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Create new role
    /// </summary>
    [HttpPost]
    [Authorize(Policy = "RequireRoleManagementPermission")]
    public async Task<ActionResult<object>> CreateRole([FromBody] object request)
    {
        try
        {
            // For now, return a placeholder response
            return Ok(new { Message = "Role creation not yet implemented" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating role");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Get role permissions
    /// </summary>
    [HttpGet("{id}/permissions")]
    public async Task<ActionResult<IEnumerable<object>>> GetRolePermissions(Guid id)
    {
        try
        {
            var permissions = await _roleService.GetRolePermissionsAsync(id);
            return Ok(permissions.Select(p => new
            {
                p.Id,
                p.Name,
                p.DisplayName,
                p.Description,
                p.Category
            }));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving permissions for role {RoleId}", id);
            return StatusCode(500, "Internal server error");
        }
    }
}