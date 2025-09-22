using Hope.Application.Common.Interfaces.SaaS;
using Hope.Application.DTOs.Requests;
using Hope.Application.DTOs.Responses;
using Hope.Core.Entities.SaaS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hope.Api.Controllers;

/// <summary>
/// API controller for organization management (tenant operations)
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrganizationsController : ControllerBase
{
    private readonly IOrganizationService _organizationService;
    private readonly ILogger<OrganizationsController> _logger;

    /// <summary>
    /// Initializes a new instance of the OrganizationsController
    /// </summary>
    /// <param name="organizationService">Organization service</param>
    /// <param name="logger">Logger</param>
    public OrganizationsController(IOrganizationService organizationService, ILogger<OrganizationsController> logger)
    {
        _organizationService = organizationService;
        _logger = logger;
    }

    /// <summary>
    /// Get current organization details
    /// </summary>
    /// <returns>Current organization information</returns>
    /// <response code="200">Organization details retrieved successfully</response>
    /// <response code="404">Organization not found</response>
    /// <response code="401">Unauthorized access</response>
    [HttpGet("current")]
    [ProducesResponseType(typeof(OrganizationResponseDto), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(401)]
    public async Task<ActionResult<OrganizationResponseDto>> GetCurrentOrganization()
    {
        try
        {
            var organizationId = GetOrganizationIdFromClaims();
            var organization = await _organizationService.GetByIdAsync(organizationId);
            
            if (organization == null)
            {
                _logger.LogWarning("Organization {OrganizationId} not found for current user", organizationId);
                return NotFound(new { Message = "Organization not found" });
            }

            var response = OrganizationResponseDto.FromEntity(organization);
            response.IsTrialActive = await _organizationService.IsTrialActiveAsync(organizationId);
            
            // Calculate days remaining for trial
            if (response.IsTrialActive && response.TrialEndDate.HasValue)
            {
                var daysRemaining = (int)(response.TrialEndDate.Value - DateTime.UtcNow).TotalDays;
                response.TrialEndDate = response.TrialEndDate;
            }

            return Ok(response);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Unauthorized access attempt to get current organization");
            return Unauthorized(new { Message = "Invalid organization context" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving current organization");
            return StatusCode(500, new { Message = "Internal server error" });
        }
    }

    /// <summary>
    /// Update organization settings
    /// </summary>
    /// <param name="request">Organization update request</param>
    /// <returns>Updated organization information</returns>
    /// <response code="200">Organization updated successfully</response>
    /// <response code="400">Invalid request data</response>
    /// <response code="404">Organization not found</response>
    /// <response code="401">Unauthorized access</response>
    [HttpPut("current")]
    [ProducesResponseType(typeof(OrganizationResponseDto), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    [ProducesResponseType(401)]
    public async Task<ActionResult<OrganizationResponseDto>> UpdateOrganization([FromBody] UpdateOrganizationRequestDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var organizationId = GetOrganizationIdFromClaims();
            var organization = await _organizationService.GetByIdAsync(organizationId);
            
            if (organization == null)
            {
                _logger.LogWarning("Organization {OrganizationId} not found for update", organizationId);
                return NotFound(new { Message = "Organization not found" });
            }

            // Update organization properties
            organization.DisplayName = request.DisplayName;
            organization.Description = request.Description;
            organization.ContactEmail = request.ContactEmail;
            organization.ContactPhone = request.ContactPhone;
            organization.TimeZone = request.TimeZone;
            organization.Currency = request.Currency;

            var updatedOrganization = await _organizationService.UpdateAsync(organization);
            
            _logger.LogInformation("Organization {OrganizationId} updated successfully by user {UserId}", 
                organizationId, GetUserIdFromClaims());

            var response = OrganizationResponseDto.FromEntity(updatedOrganization);
            response.IsTrialActive = await _organizationService.IsTrialActiveAsync(organizationId);

            return Ok(response);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Unauthorized access attempt to update organization");
            return Unauthorized(new { Message = "Invalid organization context" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating organization");
            return StatusCode(500, new { Message = "Internal server error" });
        }
    }

    /// <summary>
    /// Get organization trial status
    /// </summary>
    /// <returns>Trial status information</returns>
    /// <response code="200">Trial status retrieved successfully</response>
    /// <response code="401">Unauthorized access</response>
    [HttpGet("trial-status")]
    [ProducesResponseType(typeof(TrialStatusResponseDto), 200)]
    [ProducesResponseType(401)]
    public async Task<ActionResult<TrialStatusResponseDto>> GetTrialStatus()
    {
        try
        {
            var organizationId = GetOrganizationIdFromClaims();
            var organization = await _organizationService.GetByIdAsync(organizationId);
            
            if (organization == null)
            {
                _logger.LogWarning("Organization {OrganizationId} not found for trial status check", organizationId);
                return NotFound(new { Message = "Organization not found" });
            }

            var isTrialActive = await _organizationService.IsTrialActiveAsync(organizationId);
            var response = new TrialStatusResponseDto
            {
                IsTrialActive = isTrialActive,
                TrialEndDate = organization.TrialEndDate
            };

            // Calculate days remaining
            if (isTrialActive && organization.TrialEndDate.HasValue)
            {
                var daysRemaining = (int)Math.Ceiling((organization.TrialEndDate.Value - DateTime.UtcNow).TotalDays);
                response.DaysRemaining = Math.Max(0, daysRemaining);
            }

            return Ok(response);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Unauthorized access attempt to get trial status");
            return Unauthorized(new { Message = "Invalid organization context" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving trial status");
            return StatusCode(500, new { Message = "Internal server error" });
        }
    }

    /// <summary>
    /// Get organization settings and preferences
    /// </summary>
    /// <returns>Organization settings</returns>
    /// <response code="200">Settings retrieved successfully</response>
    /// <response code="404">Organization not found</response>
    /// <response code="401">Unauthorized access</response>
    [HttpGet("settings")]
    [ProducesResponseType(typeof(object), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(401)]
    public async Task<ActionResult<object>> GetOrganizationSettings()
    {
        try
        {
            var organizationId = GetOrganizationIdFromClaims();
            var organization = await _organizationService.GetByIdAsync(organizationId);
            
            if (organization == null)
            {
                return NotFound(new { Message = "Organization not found" });
            }

            // Parse JSON settings or return default structure
            var settings = new
            {
                General = new
                {
                    organization.TimeZone,
                    organization.Currency,
                    organization.Language
                },
                Contact = new
                {
                    organization.ContactEmail,
                    organization.ContactPhone,
                    organization.Website
                },
                Address = new
                {
                    organization.Address,
                    organization.City,
                    organization.State,
                    organization.Country,
                    organization.PostalCode
                },
                Branding = new
                {
                    organization.LogoUrl,
                    organization.DisplayName
                }
            };

            return Ok(settings);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Unauthorized access attempt to get organization settings");
            return Unauthorized(new { Message = "Invalid organization context" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving organization settings");
            return StatusCode(500, new { Message = "Internal server error" });
        }
    }

    /// <summary>
    /// Get all organizations (Super Admin only)
    /// </summary>
    /// <param name="page">Page number (default: 1)</param>
    /// <param name="pageSize">Items per page (default: 20, max: 100)</param>
    /// <param name="status">Filter by organization status</param>
    /// <returns>Paginated list of organizations</returns>
    /// <response code="200">Organizations retrieved successfully</response>
    /// <response code="403">Insufficient permissions</response>
    [HttpGet]
    [Authorize(Roles = "SuperAdmin")]
    [ProducesResponseType(typeof(object), 200)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<object>> GetOrganizations(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? status = null)
    {
        try
        {
            // Validate pagination parameters
            page = Math.Max(1, page);
            pageSize = Math.Min(100, Math.Max(1, pageSize));

            var organizations = await _organizationService.GetAllAsync();

            // Filter by status if provided
            if (!string.IsNullOrEmpty(status) && Enum.TryParse<OrganizationStatus>(status, true, out var statusEnum))
            {
                organizations = organizations.Where(o => o.Status == statusEnum);
            }

            var totalCount = organizations.Count();
            var pagedOrganizations = organizations
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(OrganizationResponseDto.FromEntity)
                .ToList();

            var response = new
            {
                Data = pagedOrganizations,
                Pagination = new
                {
                    Page = page,
                    PageSize = pageSize,
                    TotalCount = totalCount,
                    TotalPages = (int)Math.Ceiling((double)totalCount / pageSize)
                }
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving organizations list");
            return StatusCode(500, new { Message = "Internal server error" });
        }
    }

    /// <summary>
    /// Get organization by ID (Super Admin only)
    /// </summary>
    /// <param name="id">Organization ID</param>
    /// <returns>Organization details</returns>
    /// <response code="200">Organization retrieved successfully</response>
    /// <response code="404">Organization not found</response>
    /// <response code="403">Insufficient permissions</response>
    [HttpGet("{id:guid}")]
    [Authorize(Roles = "SuperAdmin")]
    [ProducesResponseType(typeof(OrganizationResponseDto), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<OrganizationResponseDto>> GetOrganization(Guid id)
    {
        try
        {
            var organization = await _organizationService.GetByIdAsync(id);
            if (organization == null)
            {
                return NotFound(new { Message = "Organization not found" });
            }

            var response = OrganizationResponseDto.FromEntity(organization);
            response.IsTrialActive = await _organizationService.IsTrialActiveAsync(id);

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving organization {OrganizationId}", id);
            return StatusCode(500, new { Message = "Internal server error" });
        }
    }

    /// <summary>
    /// Create new organization (Super Admin only)
    /// </summary>
    /// <param name="request">Organization creation request</param>
    /// <returns>Created organization</returns>
    /// <response code="201">Organization created successfully</response>
    /// <response code="400">Invalid request data</response>
    /// <response code="403">Insufficient permissions</response>
    [HttpPost]
    [Authorize(Roles = "SuperAdmin")]
    [ProducesResponseType(typeof(OrganizationResponseDto), 201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<OrganizationResponseDto>> CreateOrganization([FromBody] CreateOrganizationRequestDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            // Check if organization name is unique
            if (!await _organizationService.IsNameUniqueAsync(request.Name))
            {
                return BadRequest(new { Message = "Organization name already exists" });
            }

            var organization = new Organization
            {
                Name = request.Name,
                DisplayName = request.DisplayName,
                Description = request.Description,
                ContactEmail = request.ContactEmail,
                ContactPhone = request.ContactPhone,
                TimeZone = request.TimeZone ?? "UTC",
                Currency = request.Currency ?? "USD",
                Language = request.Language ?? "en-US",
                Status = OrganizationStatus.Active
            };

            var createdOrganization = await _organizationService.CreateWithDefaultsAsync(organization);
            var response = OrganizationResponseDto.FromEntity(createdOrganization);

            _logger.LogInformation("Organization {OrganizationName} created successfully with ID {OrganizationId}",
                createdOrganization.Name, createdOrganization.Id);

            return CreatedAtAction(nameof(GetOrganization), new { id = createdOrganization.Id }, response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating organization");
            return StatusCode(500, new { Message = "Internal server error" });
        }
    }

    /// <summary>
    /// Update organization (Super Admin only)
    /// </summary>
    /// <param name="id">Organization ID</param>
    /// <param name="request">Organization update request</param>
    /// <returns>Updated organization</returns>
    /// <response code="200">Organization updated successfully</response>
    /// <response code="400">Invalid request data</response>
    /// <response code="404">Organization not found</response>
    /// <response code="403">Insufficient permissions</response>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "SuperAdmin")]
    [ProducesResponseType(typeof(OrganizationResponseDto), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<OrganizationResponseDto>> UpdateOrganizationById(Guid id, [FromBody] UpdateOrganizationRequestDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var organization = await _organizationService.GetByIdAsync(id);
            if (organization == null)
            {
                return NotFound(new { Message = "Organization not found" });
            }

            // Update organization properties
            organization.DisplayName = request.DisplayName;
            organization.Description = request.Description;
            organization.ContactEmail = request.ContactEmail;
            organization.ContactPhone = request.ContactPhone;
            organization.TimeZone = request.TimeZone;
            organization.Currency = request.Currency;

            var updatedOrganization = await _organizationService.UpdateAsync(organization);
            var response = OrganizationResponseDto.FromEntity(updatedOrganization);

            _logger.LogInformation("Organization {OrganizationId} updated by super admin", id);

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating organization {OrganizationId}", id);
            return StatusCode(500, new { Message = "Internal server error" });
        }
    }

    /// <summary>
    /// Delete organization (Super Admin only)
    /// </summary>
    /// <param name="id">Organization ID</param>
    /// <returns>No content</returns>
    /// <response code="204">Organization deleted successfully</response>
    /// <response code="404">Organization not found</response>
    /// <response code="403">Insufficient permissions</response>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "SuperAdmin")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(403)]
    public async Task<IActionResult> DeleteOrganization(Guid id)
    {
        try
        {
            var organization = await _organizationService.GetByIdAsync(id);
            if (organization == null)
            {
                return NotFound(new { Message = "Organization not found" });
            }

            await _organizationService.DeleteAsync(id);
            
            _logger.LogInformation("Organization {OrganizationId} deleted by super admin", id);

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting organization {OrganizationId}", id);
            return StatusCode(500, new { Message = "Internal server error" });
        }
    }

    #region Private Helper Methods

    private Guid GetOrganizationIdFromClaims()
    {
        // Updated to use the correct claim name from AuthenticationService
        var organizationIdClaim = User.FindFirst("org_id")?.Value;
        if (string.IsNullOrEmpty(organizationIdClaim) || !Guid.TryParse(organizationIdClaim, out var organizationId))
        {
            throw new UnauthorizedAccessException("Invalid organization context");
        }
        return organizationId;
    }

    private Guid GetUserIdFromClaims()
    {
        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            throw new UnauthorizedAccessException("Invalid user context");
        }
        return userId;
    }

    #endregion
}