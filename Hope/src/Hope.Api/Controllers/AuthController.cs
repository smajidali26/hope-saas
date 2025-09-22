using Hope.Application.Common.Interfaces.SaaS;
using Hope.Application.DTOs.Requests;
using Hope.Application.DTOs.Responses;
using Hope.Core.Entities.SaaS;
using Hope.Application.Common.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;

namespace Hope.Api.Controllers;

/// <summary>
/// Authentication controller for user login, registration, and account management
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly IAuthenticationService _authService;
    private readonly IUserService _userService;
    private readonly IOrganizationService _organizationService;
    private readonly IEmailService _emailService;
    private readonly ILogger<AuthController> _logger;
    private readonly IConfiguration _configuration;

    /// <summary>
    /// Initializes a new instance of the AuthController
    /// </summary>
    public AuthController(
        IAuthenticationService authService,
        IUserService userService,
        IOrganizationService organizationService,
        IEmailService emailService,
        ILogger<AuthController> logger,
        IConfiguration configuration)
    {
        _authService = authService;
        _userService = userService;
        _organizationService = organizationService;
        _emailService = emailService;
        _logger = logger;
        _configuration = configuration;
    }

    /// <summary>
    /// Authenticate user and return JWT token
    /// </summary>
    /// <param name="request">Login credentials</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Authentication response with JWT token</returns>
    /// <response code="200">Login successful</response>
    /// <response code="400">Email not confirmed or invalid request</response>
    /// <response code="401">Invalid credentials</response>
    /// <response code="429">Too many login attempts</response>
    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting("AuthPolicy")]
    [ProducesResponseType(typeof(ApiResponse<AuthenticationResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<ApiResponse<AuthenticationResponseDto>>> LoginAsync(
        [FromBody] LoginRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponse<object>.ErrorResponse(
                "Invalid request data", 
                ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
        }

        try
        {
            var user = await _authService.AuthenticateAsync(request.Email, request.Password, cancellationToken);
            
            if (user == null)
            {
                _logger.LogWarning("Login attempt failed for email: {Email} from IP: {IpAddress}", 
                    request.Email, GetClientIpAddress());
                return Unauthorized(ApiResponse<object>.ErrorResponse("Invalid email or password"));
            }

            // Check if email is confirmed
            if (!user.EmailConfirmed)
            {
                _logger.LogWarning("Login attempt with unconfirmed email: {Email}", request.Email);
                return BadRequest(ApiResponse<object>.ErrorResponse(
                    "Email address has not been confirmed. Please check your email for verification instructions."));
            }

            // Check if user account is active
            if (user.Status != UserStatus.Active)
            {
                _logger.LogWarning("Login attempt for inactive user: {Email}, Status: {Status}", 
                    request.Email, user.Status);
                return BadRequest(ApiResponse<object>.ErrorResponse(
                    $"Account is {user.Status.ToString().ToLower()}. Please contact support if this is an error."));
            }

            // Generate JWT token
            var token = await _authService.GenerateJwtTokenAsync(user, cancellationToken);

            // Create session
            var ipAddress = GetClientIpAddress();
            var userAgent = GetUserAgent();
            var session = await _authService.CreateSessionAsync(user, ipAddress, userAgent, cancellationToken);

            // Create secure refresh token
            var refreshToken = await _authService.CreateRefreshTokenAsync(user, ipAddress, userAgent, cancellationToken);
            
            var response = new AuthenticationResponseDto
            {
                AccessToken = token,
                RefreshToken = refreshToken.Token,
                ExpiresAt = session.ExpiresAt,
                User = UserResponseDto.FromEntity(user),
                Organization = OrganizationResponseDto.FromEntity(user.Organization!)
            };

            // Populate user permissions
            var permissions = await _authService.GetUserPermissionsAsync(user.Id, cancellationToken);
            response.User.Permissions = permissions.ToList();

            _logger.LogInformation("User {Email} logged in successfully from IP {IpAddress}", 
                request.Email, ipAddress);

            return Ok(ApiResponse<AuthenticationResponseDto>.SuccessResponse(response, "Login successful"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during login for email: {Email} from IP: {IpAddress}", 
                request.Email, GetClientIpAddress());
            return StatusCode(500, ApiResponse<object>.ErrorResponse("An error occurred during login"));
        }
    }

    /// <summary>
    /// Register new organization with admin user
    /// </summary>
    /// <param name="request">Organization registration details</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Registration response</returns>
    /// <response code="201">Registration successful</response>
    /// <response code="400">Invalid request data or conflicts</response>
    /// <response code="429">Too many registration attempts</response>
    [HttpPost("register")]
    [AllowAnonymous]
    [EnableRateLimiting("AuthPolicy")]
    [ProducesResponseType(typeof(ApiResponse<AuthenticationResponseDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<ApiResponse<AuthenticationResponseDto>>> RegisterAsync(
        [FromBody] RegisterOrganizationRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponse<object>.ErrorResponse(
                "Invalid request data", 
                ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
        }

        try
        {
            // Check if organization name is unique
            if (!await _organizationService.IsNameUniqueAsync(request.OrganizationName, cancellationToken: cancellationToken))
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Organization name is already taken"));
            }

            // Check if user email already exists globally
            var existingUser = await _userService.GetByEmailAsync(request.ContactEmail, cancellationToken);
            if (existingUser != null)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Email address is already registered"));
            }

            // Create organization with trial settings
            var organization = new Organization
            {
                Name = request.OrganizationName,
                DisplayName = request.DisplayName,
                ContactEmail = request.ContactEmail,
                TimeZone = request.TimeZone ?? "UTC",
                Currency = request.Currency ?? "USD",
                Language = "en-US",
                Status = OrganizationStatus.PendingActivation,
                TrialEndDate = DateTime.UtcNow.AddDays(14)
            };

            var createdOrg = await _organizationService.CreateWithDefaultsAsync(organization, cancellationToken);

            // Create admin user
            var adminUser = new User
            {
                OrganizationId = createdOrg.Id,
                Email = request.ContactEmail,
                FirstName = request.AdminFirstName,
                LastName = request.AdminLastName,
                Status = UserStatus.Pending, // Changed from PendingEmailConfirmation to Pending
                EmailConfirmed = false,
                TimeZone = request.TimeZone ?? "UTC",
                Language = "en-US"
            };

            // Create user with OrganizationAdmin role
            var createdUser = await _userService.CreateUserWithRoleAsync(adminUser, request.AdminPassword, "OrganizationAdmin", cancellationToken);

            // Generate email confirmation token
            var confirmationToken = await _userService.GenerateEmailConfirmationTokenAsync(createdUser, cancellationToken);
            
            // Send welcome email with confirmation link
            try
            {
                var verificationUrl = GenerateEmailVerificationUrl(createdUser.Email, confirmationToken);
                await _emailService.SendTemplateEmailAsync(
                    createdUser.Email,
                    "welcome",
                    new
                    {
                        FirstName = createdUser.FirstName,
                        OrganizationName = createdOrg.Name,
                        Email = createdUser.Email,
                        VerificationUrl = verificationUrl
                    },
                    cancellationToken);

                _logger.LogInformation("Welcome email sent to {Email}", createdUser.Email);
            }
            catch (Exception emailEx)
            {
                _logger.LogError(emailEx, "Failed to send welcome email to {Email}", createdUser.Email);
                // Continue with registration even if email fails
            }

            // For now, auto-confirm in development
            if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development")
            {
                await _userService.ConfirmEmailAsync(createdUser, confirmationToken, cancellationToken);
                createdUser.EmailConfirmed = true;
                createdUser.Status = UserStatus.Active;
                
                // Also activate the organization
                createdOrg.Status = OrganizationStatus.Active;
                await _organizationService.UpdateAsync(createdOrg, cancellationToken);
            }

            // Generate JWT token for immediate login (only if email is confirmed)
            if (createdUser.EmailConfirmed)
            {
                var token = await _authService.GenerateJwtTokenAsync(createdUser, cancellationToken);
                var ipAddress = GetClientIpAddress();
                var userAgent = GetUserAgent();
                var session = await _authService.CreateSessionAsync(createdUser, ipAddress, userAgent, cancellationToken);
                var refreshToken = await _authService.CreateRefreshTokenAsync(createdUser, ipAddress, userAgent, cancellationToken);

                var response = new AuthenticationResponseDto
                {
                    AccessToken = token,
                    RefreshToken = refreshToken.Token,
                    ExpiresAt = session.ExpiresAt,
                    User = UserResponseDto.FromEntity(createdUser),
                    Organization = OrganizationResponseDto.FromEntity(createdOrg)
                };

                // Populate user permissions
                var permissions = await _authService.GetUserPermissionsAsync(createdUser.Id, cancellationToken);
                response.User.Permissions = permissions.ToList();

                _logger.LogInformation("New organization {OrgName} registered with admin user {Email} from IP {IpAddress}", 
                    request.OrganizationName, request.ContactEmail, GetClientIpAddress());

                return CreatedAtAction(nameof(LoginAsync), new { }, 
                    ApiResponse<AuthenticationResponseDto>.SuccessResponse(response, 
                        "Registration successful. Welcome to Hope SaaS Platform!"));
            }
            else
            {
                _logger.LogInformation("New organization {OrgName} registered, email confirmation required for {Email}", 
                    request.OrganizationName, request.ContactEmail);

                return CreatedAtAction(nameof(LoginAsync), new { }, 
                    ApiResponse<AuthenticationResponseDto>.SuccessResponse(
                        new AuthenticationResponseDto
                        {
                            AccessToken = string.Empty,
                            RefreshToken = string.Empty,
                            ExpiresAt = DateTime.UtcNow,
                            User = UserResponseDto.FromEntity(createdUser),
                            Organization = OrganizationResponseDto.FromEntity(createdOrg)
                        }, 
                        "Registration successful. Please check your email to confirm your account."));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during registration for organization: {OrgName} from IP: {IpAddress}", 
                request.OrganizationName, GetClientIpAddress());
            return StatusCode(500, ApiResponse<object>.ErrorResponse("An error occurred during registration"));
        }
    }

    /// <summary>
    /// Logout user and invalidate session
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Logout response</returns>
    /// <response code="200">Logout successful</response>
    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<object>>> LogoutAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var authHeader = Request.Headers.Authorization.FirstOrDefault();
            if (authHeader != null && authHeader.StartsWith("Bearer "))
            {
                var token = authHeader["Bearer ".Length..].Trim();
                await _authService.InvalidateSessionAsync(token, cancellationToken);
            }

            var userId = GetCurrentUserId();
            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            
            _logger.LogInformation("User {UserId} ({Email}) logged out from IP {IpAddress}", 
                userId, userEmail, GetClientIpAddress());

            return Ok(ApiResponse<object>.SuccessResponse(data: null, "Logout successful"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during logout for user {UserId}", GetCurrentUserId());
            return StatusCode(500, ApiResponse<object>.ErrorResponse("An error occurred during logout"));
        }
    }

    /// <summary>
    /// Request password reset
    /// </summary>
    /// <param name="request">Password reset request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Password reset response</returns>
    /// <response code="200">Reset instructions sent (if email exists)</response>
    /// <response code="429">Too many reset attempts</response>
    [HttpPost("forgot-password")]
    [AllowAnonymous]
    [EnableRateLimiting("AuthPolicy")]
    [ProducesResponseType(typeof(ApiResponse<PasswordResetResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<ApiResponse<PasswordResetResponseDto>>> ForgotPasswordAsync(
        [FromBody] ForgotPasswordRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponse<object>.ErrorResponse(
                "Invalid request data", 
                ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
        }

        try
        {
            var user = await _userService.GetByEmailAsync(request.Email, cancellationToken);
            
            // Always return success to prevent email enumeration
            var response = new PasswordResetResponseDto
            {
                Success = true,
                Message = "If the email address exists in our system, you will receive password reset instructions within the next few minutes."
            };

            if (user != null && user.Status == UserStatus.Active)
            {
                // Generate password reset token
                var resetToken = await _userService.GeneratePasswordResetTokenAsync(user, cancellationToken);
                
                try
                {
                    var resetUrl = GeneratePasswordResetUrl(user.Email, resetToken);
                    await _emailService.SendTemplateEmailAsync(
                        user.Email,
                        "password-reset",
                        new
                        {
                            FirstName = user.FirstName,
                            Email = user.Email,
                            ResetUrl = resetUrl,
                            IpAddress = GetClientIpAddress()
                        },
                        cancellationToken);

                    _logger.LogInformation("Password reset email sent to {Email}", user.Email);
                }
                catch (Exception emailEx)
                {
                    _logger.LogError(emailEx, "Failed to send password reset email to {Email}", user.Email);
                    // Don't expose email sending failures to prevent information disclosure
                }
                
                _logger.LogInformation("Password reset requested for user: {Email} from IP: {IpAddress}", 
                    request.Email, GetClientIpAddress());
            }
            else
            {
                _logger.LogWarning("Password reset requested for non-existent or inactive user: {Email} from IP: {IpAddress}", 
                    request.Email, GetClientIpAddress());
            }

            return Ok(ApiResponse<PasswordResetResponseDto>.SuccessResponse(response));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during password reset request for email: {Email} from IP: {IpAddress}", 
                request.Email, GetClientIpAddress());
            return StatusCode(500, ApiResponse<object>.ErrorResponse("An error occurred while processing the request"));
        }
    }

    /// <summary>
    /// Reset password with token
    /// </summary>
    /// <param name="request">Password reset details</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Password reset response</returns>
    /// <response code="200">Password reset successful</response>
    /// <response code="400">Invalid or expired token</response>
    /// <response code="429">Too many reset attempts</response>
    [HttpPost("reset-password")]
    [AllowAnonymous]
    [EnableRateLimiting("AuthPolicy")]
    [ProducesResponseType(typeof(ApiResponse<PasswordResetResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<ApiResponse<PasswordResetResponseDto>>> ResetPasswordAsync(
        [FromBody] ResetPasswordRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponse<object>.ErrorResponse(
                "Invalid request data", 
                ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
        }

        try
        {
            var user = await _userService.GetByEmailAsync(request.Email, cancellationToken);
            if (user == null)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Invalid or expired reset token"));
            }

            // Validate password reset token
            var isValidToken = await _userService.ValidatePasswordResetTokenAsync(user, request.Token, cancellationToken);
            if (!isValidToken)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Invalid or expired reset token"));
            }

            // Reset password
            var success = await _userService.ChangePasswordAsync(user.Id, request.NewPassword, cancellationToken);
            if (!success)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Failed to reset password"));
            }

            // Clear password reset token
            await _userService.ClearPasswordResetTokenAsync(user, cancellationToken);

            var response = new PasswordResetResponseDto
            {
                Success = true,
                Message = "Password has been reset successfully. You can now log in with your new password."
            };

            _logger.LogInformation("Password reset completed for user: {Email} from IP: {IpAddress}", 
                request.Email, GetClientIpAddress());

            return Ok(ApiResponse<PasswordResetResponseDto>.SuccessResponse(response));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during password reset for email: {Email} from IP: {IpAddress}", 
                request.Email, GetClientIpAddress());
            return BadRequest(ApiResponse<object>.ErrorResponse("Invalid or expired reset token"));
        }
    }

    /// <summary>
    /// Verify email address
    /// </summary>
    /// <param name="request">Email verification request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Email verification response</returns>
    /// <response code="200">Email verified successfully</response>
    /// <response code="400">Invalid or expired token</response>
    [HttpPost("verify-email")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<EmailVerificationResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<EmailVerificationResponseDto>>> VerifyEmailAsync(
        [FromBody] VerifyEmailRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponse<object>.ErrorResponse(
                "Invalid request data", 
                ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
        }

        try
        {
            var user = await _userService.GetByEmailAsync(request.Email, cancellationToken);
            if (user == null)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Invalid verification token"));
            }

            if (user.EmailConfirmed)
            {
                var response = new EmailVerificationResponseDto
                {
                    Success = true,
                    Message = "Email address is already verified"
                };
                return Ok(ApiResponse<EmailVerificationResponseDto>.SuccessResponse(response));
            }

            var success = await _userService.ConfirmEmailAsync(user, request.Token, cancellationToken);
            if (!success)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Invalid or expired verification token"));
            }

            // Activate organization if this is the first user
            if (user.Organization != null && user.Organization.Status == OrganizationStatus.PendingActivation)
            {
                user.Organization.Status = OrganizationStatus.Active;
                await _organizationService.UpdateAsync(user.Organization, cancellationToken);
            }

            var verificationResponse = new EmailVerificationResponseDto
            {
                Success = true,
                Message = "Email address has been verified successfully. You can now log in to your account."
            };

            _logger.LogInformation("Email verified for user: {Email} from IP: {IpAddress}", 
                request.Email, GetClientIpAddress());

            return Ok(ApiResponse<EmailVerificationResponseDto>.SuccessResponse(verificationResponse));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during email verification for: {Email} from IP: {IpAddress}", 
                request.Email, GetClientIpAddress());
            return BadRequest(ApiResponse<object>.ErrorResponse("Invalid or expired verification token"));
        }
    }

    /// <summary>
    /// Refresh JWT token
    /// </summary>
    /// <param name="request">Token refresh request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>New authentication tokens</returns>
    /// <response code="200">Token refreshed successfully</response>
    /// <response code="401">Invalid refresh token</response>
    [HttpPost("refresh")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<AuthenticationResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiResponse<AuthenticationResponseDto>>> RefreshTokenAsync(
        [FromBody] RefreshTokenRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponse<object>.ErrorResponse(
                "Invalid request data", 
                ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
        }

        try
        {
            // Validate refresh token
            var refreshToken = await _authService.ValidateRefreshTokenAsync(request.RefreshToken, cancellationToken);
            if (refreshToken == null)
            {
                _logger.LogWarning("Invalid refresh token attempt from IP: {IpAddress}", GetClientIpAddress());
                return Unauthorized(ApiResponse<object>.ErrorResponse("Invalid refresh token"));
            }

            var user = refreshToken.User;
            
            // Check if user is still active
            if (user.Status != UserStatus.Active)
            {
                await _authService.RevokeRefreshTokenAsync(request.RefreshToken, "User account inactive", cancellationToken: cancellationToken);
                return Unauthorized(ApiResponse<object>.ErrorResponse("Account is no longer active"));
            }

            // Generate new tokens
            var newAccessToken = await _authService.GenerateJwtTokenAsync(user, cancellationToken);
            var ipAddress = GetClientIpAddress();
            var userAgent = GetUserAgent();
            var newRefreshToken = await _authService.CreateRefreshTokenAsync(user, ipAddress, userAgent, cancellationToken);

            // Revoke old refresh token (replace with new one)
            await _authService.RevokeRefreshTokenAsync(request.RefreshToken, "Replaced by new token", 
                revokedByUserId: user.Id, replacedByToken: newRefreshToken.Token, cancellationToken);

            // Create new session
            var session = await _authService.CreateSessionAsync(user, ipAddress, userAgent, cancellationToken);

            var response = new AuthenticationResponseDto
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken.Token,
                ExpiresAt = session.ExpiresAt,
                User = UserResponseDto.FromEntity(user),
                Organization = OrganizationResponseDto.FromEntity(user.Organization!)
            };

            // Populate user permissions
            var permissions = await _authService.GetUserPermissionsAsync(user.Id, cancellationToken);
            response.User.Permissions = permissions.ToList();

            _logger.LogInformation("Token refreshed successfully for user {UserId} from IP {IpAddress}", 
                user.Id, ipAddress);

            return Ok(ApiResponse<AuthenticationResponseDto>.SuccessResponse(response, "Token refreshed successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during token refresh from IP: {IpAddress}", GetClientIpAddress());
            return StatusCode(500, ApiResponse<object>.ErrorResponse("An error occurred during token refresh"));
        }
    }

    /// <summary>
    /// Get current user profile
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Current user profile</returns>
    /// <response code="200">User profile retrieved successfully</response>
    /// <response code="404">User not found</response>
    /// <response code="401">Unauthorized</response>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<UserResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiResponse<UserResponseDto>>> GetCurrentUserAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var userId = GetCurrentUserId();
            if (userId == Guid.Empty)
            {
                return Unauthorized(ApiResponse<object>.ErrorResponse("Invalid user context"));
            }

            var user = await _userService.GetByIdAsync(userId, cancellationToken);
            if (user == null)
            {
                _logger.LogWarning("User profile requested for non-existent user {UserId}", userId);
                return NotFound(ApiResponse<object>.ErrorResponse("User not found"));
            }

            var userResponse = UserResponseDto.FromEntity(user);
            var permissions = await _authService.GetUserPermissionsAsync(userId, cancellationToken);
            userResponse.Permissions = permissions.ToList();

            return Ok(ApiResponse<UserResponseDto>.SuccessResponse(userResponse));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting current user profile for user {UserId}", GetCurrentUserId());
            return StatusCode(500, ApiResponse<object>.ErrorResponse("An error occurred while retrieving user profile"));
        }
    }

    /// <summary>
    /// Resend email verification
    /// </summary>
    /// <param name="request">Email for resending verification</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Resend response</returns>
    /// <response code="200">Verification email sent (if email exists)</response>
    /// <response code="400">Email already verified</response>
    /// <response code="429">Too many requests</response>
    [HttpPost("resend-verification")]
    [AllowAnonymous]
    [EnableRateLimiting("AuthPolicy")]
    [ProducesResponseType(typeof(ApiResponse<EmailVerificationResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<ApiResponse<EmailVerificationResponseDto>>> ResendVerificationAsync(
        [FromBody] ForgotPasswordRequestDto request, // Reusing DTO as it only needs email
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponse<object>.ErrorResponse(
                "Invalid request data", 
                ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
        }

        try
        {
            var user = await _userService.GetByEmailAsync(request.Email, cancellationToken);
            
            // Always return success to prevent email enumeration
            var response = new EmailVerificationResponseDto
            {
                Success = true,
                Message = "If your email address exists and is not yet verified, you will receive verification instructions."
            };

            if (user != null && !user.EmailConfirmed)
            {
                var confirmationToken = await _userService.GenerateEmailConfirmationTokenAsync(user, cancellationToken);
                
                try
                {
                    var verificationUrl = GenerateEmailVerificationUrl(user.Email, confirmationToken);
                    await _emailService.SendTemplateEmailAsync(
                        user.Email,
                        "email-verification",
                        new
                        {
                            FirstName = user.FirstName,
                            Email = user.Email,
                            VerificationUrl = verificationUrl
                        },
                        cancellationToken);

                    _logger.LogInformation("Verification email resent to {Email}", user.Email);
                }
                catch (Exception emailEx)
                {
                    _logger.LogError(emailEx, "Failed to resend verification email to {Email}", user.Email);
                    // Don't expose email sending failures
                }
                
                _logger.LogInformation("Email verification resent for user: {Email} from IP: {IpAddress}", 
                    request.Email, GetClientIpAddress());
            }
            else if (user?.EmailConfirmed == true)
            {
                response.Message = "Email address is already verified";
            }

            return Ok(ApiResponse<EmailVerificationResponseDto>.SuccessResponse(response));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error resending verification email for: {Email} from IP: {IpAddress}", 
                request.Email, GetClientIpAddress());
            return StatusCode(500, ApiResponse<object>.ErrorResponse("An error occurred while processing the request"));
        }
    }

    #region Private Helper Methods

    private string GetClientIpAddress()
    {
        var ipAddress = Request.Headers["X-Forwarded-For"].FirstOrDefault();
        if (string.IsNullOrEmpty(ipAddress))
        {
            ipAddress = Request.Headers["X-Real-IP"].FirstOrDefault();
        }
        if (string.IsNullOrEmpty(ipAddress))
        {
            ipAddress = Request.HttpContext.Connection.RemoteIpAddress?.ToString();
        }
        return ipAddress ?? "Unknown";
    }

    private string GetUserAgent()
    {
        return Request.Headers.UserAgent.ToString() ?? "Unknown";
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        return userIdClaim != null && Guid.TryParse(userIdClaim.Value, out var userId) ? userId : Guid.Empty;
    }

    private string GenerateEmailVerificationUrl(string email, string token)
    {
        var baseUrl = _configuration["Frontend:BaseUrl"] ?? "https://localhost:3000";
        return $"{baseUrl}/verify-email?email={Uri.EscapeDataString(email)}&token={Uri.EscapeDataString(token)}";
    }

    private string GeneratePasswordResetUrl(string email, string token)
    {
        var baseUrl = _configuration["Frontend:BaseUrl"] ?? "https://localhost:3000";
        return $"{baseUrl}/reset-password?email={Uri.EscapeDataString(email)}&token={Uri.EscapeDataString(token)}";
    }

    #endregion
}