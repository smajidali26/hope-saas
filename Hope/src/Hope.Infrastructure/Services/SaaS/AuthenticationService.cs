using Hope.Application.Common.Interfaces.SaaS;
using Hope.Core.Entities.SaaS;
using Hope.Core.Configuration;
using Hope.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BCrypt.Net;

namespace Hope.Infrastructure.Services.SaaS;

/// <summary>
/// Authentication service implementation for JWT-based authentication
/// </summary>
public class AuthenticationService : IAuthenticationService
{
    private readonly HopeDbContext _context;
    private readonly ILogger<AuthenticationService> _logger;
    private readonly JwtOptions _jwtOptions;

    public AuthenticationService(
        HopeDbContext context,
        IOptions<JwtOptions> jwtOptions,
        ILogger<AuthenticationService> logger)
    {
        _context = context;
        _logger = logger;
        _jwtOptions = jwtOptions.Value;
    }

    public async Task<User?> AuthenticateAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email, nameof(email));
        ArgumentException.ThrowIfNullOrWhiteSpace(password, nameof(password));

        try
        {
            var user = await _context.Users
                .Include(u => u.Organization)
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                        .ThenInclude(r => r.RolePermissions)
                            .ThenInclude(rp => rp.Permission)
                .Include(u => u.UserPermissions)
                    .ThenInclude(up => up.Permission)
                .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower(), cancellationToken);

            if (user == null)
            {
                _logger.LogWarning("Authentication failed: User not found for email {Email}", email);
                return null;
            }

            // Check if user is active
            if (user.Status != UserStatus.Active)
            {
                _logger.LogWarning("Authentication failed: User {Email} is not active (Status: {Status})", email, user.Status);
                return null;
            }

            // Verify password
            if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            {
                _logger.LogWarning("Authentication failed: Invalid password for user {Email}", email);
                return null;
            }

            // Update last login
            user.LastLoginAt = DateTime.UtcNow;
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("User {Email} authenticated successfully", email);
            return user;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during authentication for user {Email}", email);
            return null;
        }
    }

    public async Task<string> GenerateJwtTokenAsync(User user, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(user);

        try
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_jwtOptions.Secret);

            // Get user permissions
            var permissions = await GetUserPermissionsAsync(user.Id, cancellationToken);

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Email, user.Email),
                new(ClaimTypes.Name, $"{user.FirstName} {user.LastName}"),
                new("org_id", user.OrganizationId.ToString()),
                new("org_name", user.Organization?.Name ?? ""),
                new("user_status", user.Status.ToString()),
                new("email_confirmed", user.EmailConfirmed.ToString()),
                new("2fa_enabled", user.TwoFactorEnabled.ToString())
            };

            // Add role claims
            foreach (var userRole in user.UserRoles.Where(ur => ur.Role.IsActive))
            {
                claims.Add(new Claim(ClaimTypes.Role, userRole.Role.Name));
            }

            // Add permission claims
            foreach (var permission in permissions)
            {
                claims.Add(new Claim("permission", permission));
            }

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(_jwtOptions.AccessTokenExpiryMinutes),
                Issuer = _jwtOptions.Issuer,
                Audience = _jwtOptions.Audience,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            var tokenString = tokenHandler.WriteToken(token);

            _logger.LogInformation("JWT token generated for user {UserId}", user.Id);
            return tokenString;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating JWT token for user {UserId}", user.Id);
            throw;
        }
    }

    public async Task<bool> ValidateTokenAsync(string token, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(token, nameof(token));

        try
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_jwtOptions.Secret);

            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = true,
                ValidIssuer = _jwtOptions.Issuer,
                ValidateAudience = true,
                ValidAudience = _jwtOptions.Audience,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };

            var principal = tokenHandler.ValidateToken(token, validationParameters, out var validatedToken);
            
            // Additional validation: check if user still exists and is active
            if (principal.Identity?.IsAuthenticated == true)
            {
                var userIdClaim = principal.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim != null && Guid.TryParse(userIdClaim.Value, out var userId))
                {
                    var user = await _context.Users
                        .FirstOrDefaultAsync(u => u.Id == userId && u.Status == UserStatus.Active, cancellationToken);
                    
                    return user != null;
                }
            }

            return false;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Token validation failed");
            return false;
        }
    }

    public async Task<UserSession> CreateSessionAsync(User user, string ipAddress, string userAgent, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(user);
        ArgumentException.ThrowIfNullOrWhiteSpace(ipAddress, nameof(ipAddress));

        try
        {
            // Generate JWT token for this session
            var jwtToken = await GenerateJwtTokenAsync(user, cancellationToken);

            var session = new UserSession
            {
                UserId = user.Id,
                SessionToken = jwtToken,
                IpAddress = ipAddress,
                UserAgent = userAgent ?? "",
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddMinutes(_jwtOptions.AccessTokenExpiryMinutes),
                IsActive = true,
                LastActivityAt = DateTime.UtcNow
            };

            _context.UserSessions.Add(session);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Session created for user {UserId} from IP {IpAddress}", user.Id, ipAddress);
            return session;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating session for user {UserId}", user.Id);
            throw;
        }
    }

    public async Task<RefreshToken> CreateRefreshTokenAsync(User user, string ipAddress, string userAgent, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(user);
        ArgumentException.ThrowIfNullOrWhiteSpace(ipAddress, nameof(ipAddress));

        try
        {
            // Generate secure refresh token
            var randomBytes = new byte[32];
            using var rng = System.Security.Cryptography.RandomNumberGenerator.Create();
            rng.GetBytes(randomBytes);
            var token = Convert.ToBase64String(randomBytes);

            var refreshToken = new RefreshToken
            {
                UserId = user.Id,
                Token = token,
                ExpiresAt = DateTime.UtcNow.AddMinutes(_jwtOptions.RefreshTokenExpiryMinutes),
                IpAddress = ipAddress,
                UserAgent = userAgent ?? "",
                CreatedAt = DateTime.UtcNow
            };

            _context.RefreshTokens.Add(refreshToken);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Refresh token created for user {UserId} from IP {IpAddress}", user.Id, ipAddress);
            return refreshToken;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating refresh token for user {UserId}", user.Id);
            throw;
        }
    }

    public async Task<RefreshToken?> ValidateRefreshTokenAsync(string token, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(token, nameof(token));

        try
        {
            var refreshToken = await _context.RefreshTokens
                .Include(rt => rt.User)
                .FirstOrDefaultAsync(rt => rt.Token == token, cancellationToken);

            if (refreshToken?.IsActive != true)
            {
                return null;
            }

            return refreshToken;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating refresh token");
            return null;
        }
    }

    public async Task RevokeRefreshTokenAsync(string token, string reason, Guid? revokedByUserId = null, string? replacedByToken = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(token, nameof(token));

        try
        {
            var refreshToken = await _context.RefreshTokens
                .FirstOrDefaultAsync(rt => rt.Token == token, cancellationToken);

            if (refreshToken != null)
            {
                refreshToken.Revoke(reason, revokedByUserId, replacedByToken);
                await _context.SaveChangesAsync(cancellationToken);

                _logger.LogInformation("Refresh token revoked for user {UserId}. Reason: {Reason}", 
                    refreshToken.UserId, reason);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error revoking refresh token");
            throw;
        }
    }

    public async Task InvalidateSessionAsync(string sessionToken, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sessionToken, nameof(sessionToken));

        try
        {
            var session = await _context.UserSessions
                .FirstOrDefaultAsync(s => s.SessionToken == sessionToken, cancellationToken);

            if (session != null)
            {
                session.IsActive = false;
                await _context.SaveChangesAsync(cancellationToken);

                _logger.LogInformation("Session invalidated for user {UserId}", session.UserId);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error invalidating session");
            throw;
        }
    }

    public async Task<IEnumerable<string>> GetUserPermissionsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        try
        {
            var permissions = new HashSet<string>();

            // Get permissions from roles
            var rolePermissions = await _context.UserRoles
                .Where(ur => ur.UserId == userId)
                .Include(ur => ur.Role)
                    .ThenInclude(r => r.RolePermissions)
                        .ThenInclude(rp => rp.Permission)
                .SelectMany(ur => ur.Role.RolePermissions.Select(rp => rp.Permission.Name))
                .ToListAsync(cancellationToken);

            foreach (var permission in rolePermissions)
            {
                permissions.Add(permission);
            }

            // Get direct user permissions (grants and denials)
            var userPermissions = await _context.UserPermissions
                .Where(up => up.UserId == userId && (up.ExpiresAt == null || up.ExpiresAt > DateTime.UtcNow))
                .Include(up => up.Permission)
                .ToListAsync(cancellationToken);

            foreach (var userPermission in userPermissions)
            {
                if (userPermission.IsGranted)
                {
                    permissions.Add(userPermission.Permission.Name);
                }
                else
                {
                    permissions.Remove(userPermission.Permission.Name); // Explicit denial
                }
            }

            return permissions;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting permissions for user {UserId}", userId);
            return Enumerable.Empty<string>();
        }
    }

    public async Task<bool> HasPermissionAsync(Guid userId, string permission, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(permission, nameof(permission));

        try
        {
            var permissions = await GetUserPermissionsAsync(userId, cancellationToken);
            return permissions.Contains(permission);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking permission {Permission} for user {UserId}", permission, userId);
            return false;
        }
    }
}