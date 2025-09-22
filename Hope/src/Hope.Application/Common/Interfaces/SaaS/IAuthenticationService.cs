using Hope.Core.Entities.SaaS;

namespace Hope.Application.Common.Interfaces.SaaS;

/// <summary>
/// Authentication service interface for user authentication and authorization
/// </summary>
public interface IAuthenticationService
{
    Task<User?> AuthenticateAsync(string email, string password, CancellationToken cancellationToken = default);
    Task<string> GenerateJwtTokenAsync(User user, CancellationToken cancellationToken = default);
    Task<bool> ValidateTokenAsync(string token, CancellationToken cancellationToken = default);
    Task<UserSession> CreateSessionAsync(User user, string ipAddress, string userAgent, CancellationToken cancellationToken = default);
    Task InvalidateSessionAsync(string sessionToken, CancellationToken cancellationToken = default);
    Task<RefreshToken> CreateRefreshTokenAsync(User user, string ipAddress, string userAgent, CancellationToken cancellationToken = default);
    Task<RefreshToken?> ValidateRefreshTokenAsync(string token, CancellationToken cancellationToken = default);
    Task RevokeRefreshTokenAsync(string token, string reason, Guid? revokedByUserId = null, string? replacedByToken = null, CancellationToken cancellationToken = default);
    Task<IEnumerable<string>> GetUserPermissionsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<bool> HasPermissionAsync(Guid userId, string permission, CancellationToken cancellationToken = default);
}