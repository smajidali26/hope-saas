using Hope.Application.Common.Interfaces.SaaS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

namespace Hope.Api.Controllers;

/// <summary>
/// API controller for permissions management
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PermissionsController : ControllerBase
{
    private readonly IPermissionService _permissionService;
    private readonly ILogger<PermissionsController> _logger;

    /// <summary>
    /// Initializes a new instance of the PermissionsController
    /// </summary>
    /// <param name="permissionService">Permission service</param>
    /// <param name="logger">Logger</param>
    public PermissionsController(
        IPermissionService permissionService,
        ILogger<PermissionsController> logger)
    {
        _permissionService = permissionService;
        _logger = logger;
    }

    /// <summary>
    /// Get all permissions
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<object>>> GetPermissions()
    {
        try
        {
            var permissions = await _permissionService.GetAllAsync();
            return Ok(permissions.Select(p => new
            {
                p.Id,
                p.Name,
                p.DisplayName,
                p.Description,
                p.Category,
                p.IsActive
            }));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving permissions");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Get permissions by category
    /// </summary>
    [HttpGet("categories/{category}")]
    public async Task<ActionResult<IEnumerable<object>>> GetPermissionsByCategory(string category)
    {
        try
        {
            var permissions = await _permissionService.GetByCategoryAsync(category);
            return Ok(permissions.Select(p => new
            {
                p.Id,
                p.Name,
                p.DisplayName,
                p.Description,
                p.Category,
                p.IsActive
            }));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving permissions for category {Category}", category);
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Get permission categories
    /// </summary>
    [HttpGet("categories")]
    public async Task<ActionResult<IEnumerable<string>>> GetPermissionCategories()
    {
        try
        {
            var categories = await _permissionService.GetCategoriesAsync();
            return Ok(categories);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving permission categories");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Get current user's permissions
    /// </summary>
    [HttpGet("my-permissions")]
    public async Task<ActionResult<IEnumerable<object>>> GetMyPermissions()
    {
        try
        {
            var userId = GetUserIdFromClaims();
            var permissions = await _permissionService.GetUserPermissionsAsync(userId);
            return Ok(permissions.Select(p => new
            {
                p.Id,
                p.Name,
                p.DisplayName,
                p.Description,
                p.Category,
                p.IsActive
            }));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving user permissions");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Check if current user has specific permission
    /// </summary>
    [HttpGet("check/{permissionName}")]
    public async Task<ActionResult<bool>> CheckPermission(string permissionName)
    {
        try
        {
            var userId = GetUserIdFromClaims();
            var hasPermission = await _permissionService.UserHasPermissionAsync(userId, permissionName);
            return Ok(hasPermission);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking permission {Permission}", permissionName);
            return StatusCode(500, "Internal server error");
        }
    }

    private Guid GetUserIdFromClaims()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? 
                          User.FindFirst("sub")?.Value ?? 
                          User.FindFirst("user_id")?.Value;
        
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            throw new UnauthorizedAccessException("Invalid user context");
        }
        return userId;
    }
}