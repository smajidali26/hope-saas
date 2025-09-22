using Hope.Application.DTOs.Responses;
using Hope.Application.DTOs.Requests;
using Hope.Application.Common.Interfaces.SaaS;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Hope.Api.Controllers;

/// <summary>
/// API controller for user management
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ILogger<UsersController> _logger;

    /// <summary>
    /// Initializes a new instance of the UsersController
    /// </summary>
    /// <param name="userService">User service</param>
    /// <param name="logger">Logger</param>
    public UsersController(IUserService userService, ILogger<UsersController> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    /// <summary>
    /// Get all users in the current organization
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PaginatedResponse<UserResponseDto>>> GetUsers([FromQuery] PaginationRequestDto request)
    {
        try
        {
            var organizationId = GetOrganizationIdFromClaims();
            var users = await _userService.GetByOrganizationIdAsync(organizationId);
            
            var userDtos = users.Select(UserResponseDto.FromEntity);
            
            return Ok(new PaginatedResponse<UserResponseDto>
            {
                Data = userDtos,
                TotalCount = userDtos.Count(),
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving users");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Get user by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<UserResponseDto>> GetUser(Guid id)
    {
        try
        {
            var user = await _userService.GetByIdAsync(id);
            if (user == null)
                return NotFound("User not found");

            return Ok(UserResponseDto.FromEntity(user));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving user {UserId}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Create a new user
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<UserResponseDto>> CreateUser([FromBody] CreateUserRequestDto request)
    {
        try
        {
            var organizationId = GetOrganizationIdFromClaims();
            
            var user = new Hope.Core.Entities.SaaS.User
            {
                OrganizationId = organizationId,
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                PhoneNumber = request.PhoneNumber
            };

            var createdUser = await _userService.CreateUserAsync(user, request.Password);
            return CreatedAtAction(nameof(GetUser), new { id = createdUser.Id }, UserResponseDto.FromEntity(createdUser));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating user");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Update user information
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<UserResponseDto>> UpdateUser(Guid id, [FromBody] UpdateUserRequestDto request)
    {
        try
        {
            var user = await _userService.GetByIdAsync(id);
            if (user == null)
                return NotFound("User not found");

            user.FirstName = request.FirstName;
            user.LastName = request.LastName;
            user.PhoneNumber = request.PhoneNumber;

            var updatedUser = await _userService.UpdateAsync(user);
            return Ok(UserResponseDto.FromEntity(updatedUser));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user {UserId}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Change user password
    /// </summary>
    [HttpPost("{id}/change-password")]
    public async Task<ActionResult> ChangePassword(Guid id, [FromBody] ChangePasswordRequestDto request)
    {
        try
        {
            var success = await _userService.ChangePasswordAsync(id, request.CurrentPassword, request.NewPassword);
            
            if (!success)
                return BadRequest("Invalid current password");

            return Ok(new { message = "Password changed successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error changing password for user {UserId}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    private Guid GetOrganizationIdFromClaims()
    {
        var organizationIdClaim = User.FindFirst("organization_id")?.Value;
        if (string.IsNullOrEmpty(organizationIdClaim) || !Guid.TryParse(organizationIdClaim, out var organizationId))
        {
            throw new UnauthorizedAccessException("Invalid organization context");
        }
        return organizationId;
    }
}