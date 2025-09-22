using Hope.Core.Entities.SaaS;

namespace Hope.Application.Common.Interfaces.SaaS;

/// <summary>
/// User service interface for SaaS user management
/// </summary>
public interface IUserService
{
    Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<User?> GetByEmailAsync(string email, Guid organizationId, CancellationToken cancellationToken = default);
    Task<IEnumerable<User>> GetByOrganizationAsync(Guid organizationId, CancellationToken cancellationToken = default);
    Task<IEnumerable<User>> GetByOrganizationIdAsync(Guid organizationId, CancellationToken cancellationToken = default);
    Task<User> CreateAsync(User user, string password, CancellationToken cancellationToken = default);
    Task<User> CreateUserAsync(User user, string password, CancellationToken cancellationToken = default);
    Task<User> CreateUserWithRoleAsync(User user, string password, string roleName, CancellationToken cancellationToken = default);
    Task<User> UpdateAsync(User user, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ValidatePasswordAsync(User user, string password, CancellationToken cancellationToken = default);
    Task<bool> ChangePasswordAsync(Guid userId, string currentPassword, string newPassword, CancellationToken cancellationToken = default);
    Task<bool> ChangePasswordAsync(Guid userId, string newPassword, CancellationToken cancellationToken = default);
    Task<string> GenerateEmailConfirmationTokenAsync(User user, CancellationToken cancellationToken = default);
    Task<bool> ConfirmEmailAsync(User user, string token, CancellationToken cancellationToken = default);
    Task<string> GeneratePasswordResetTokenAsync(User user, CancellationToken cancellationToken = default);
    Task<bool> ValidatePasswordResetTokenAsync(User user, string token, CancellationToken cancellationToken = default);
    Task ClearPasswordResetTokenAsync(User user, CancellationToken cancellationToken = default);
    Task<bool> IsEmailUniqueAsync(string email, Guid organizationId, Guid? excludeId = null, CancellationToken cancellationToken = default);
    
    // Role Management
    Task AssignRoleToUserAsync(Guid userId, Guid roleId, CancellationToken cancellationToken = default);
    Task RemoveRoleFromUserAsync(Guid userId, Guid roleId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Role>> GetUserRolesAsync(Guid userId, CancellationToken cancellationToken = default);
}