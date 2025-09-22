using Hope.Application.Common.Interfaces.SaaS;
using Hope.Application.DTOs.Requests;
using Hope.Application.DTOs.Responses;
using Hope.Core.Entities.SaaS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Hope.Api.Controllers;

/// <summary>
/// API controller for subscription management
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SubscriptionsController : ControllerBase
{
    private readonly ISubscriptionService _subscriptionService;
    private readonly ILogger<SubscriptionsController> _logger;

    /// <summary>
    /// Initializes a new instance of the SubscriptionsController
    /// </summary>
    /// <param name="subscriptionService">Subscription service</param>
    /// <param name="logger">Logger</param>
    public SubscriptionsController(
        ISubscriptionService subscriptionService,
        ILogger<SubscriptionsController> logger)
    {
        _subscriptionService = subscriptionService;
        _logger = logger;
    }

    /// <summary>
    /// Get current organization's subscription
    /// </summary>
    [HttpGet("current")]
    public async Task<ActionResult<SubscriptionResponseDto>> GetCurrentSubscription()
    {
        try
        {
            var organizationId = GetOrganizationIdFromClaims();
            var subscription = await _subscriptionService.GetCurrentByOrganizationIdAsync(organizationId);
            
            if (subscription == null)
                return NotFound("No active subscription found");

            return Ok(SubscriptionResponseDto.FromEntity(subscription));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving current subscription");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Get subscription plans
    /// </summary>
    [HttpGet("plans")]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<object>>> GetSubscriptionPlans()
    {
        try
        {
            var plans = await _subscriptionService.GetAvailablePlansAsync();
            return Ok(plans.Select(p => new { p.Id, p.Name, p.DisplayName, p.Description, p.Price }));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving subscription plans");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Cancel subscription
    /// </summary>
    [HttpPost("cancel")]
    public async Task<ActionResult> CancelSubscription([FromBody] object request)
    {
        try
        {
            var organizationId = GetOrganizationIdFromClaims();
            await _subscriptionService.CancelSubscriptionAsync(organizationId, "User requested cancellation");
            
            return Ok(new { Message = "Subscription cancelled successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error cancelling subscription");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Get subscription usage
    /// </summary>
    [HttpGet("usage")]
    public async Task<ActionResult<object>> GetUsageAnalytics()
    {
        try
        {
            var organizationId = GetOrganizationIdFromClaims();
            var usage = await _subscriptionService.GetUsageAnalyticsAsync(organizationId);
            
            return Ok(usage);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving usage analytics");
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