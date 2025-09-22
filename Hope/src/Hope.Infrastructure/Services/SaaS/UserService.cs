using Hope.Application.Common.Interfaces.SaaS;
using Hope.Core.Entities.SaaS;
using Hope.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using BCrypt.Net;

namespace Hope.Infrastructure.Services.SaaS;

public class UserService : BaseAggregateService<User>, IUserService
{
    private readonly ILogger<UserService> _logger;

    public UserService(HopeDbContext context, ILogger<UserService> logger) : base(context)
    {
        _logger = logger;
    }

    public override async Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .Include(u => u.Organization)
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .Include(u => u.UserPermissions)
                .ThenInclude(up => up.Permission)
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
    }

    public async Task<User?> GetByEmailAsync(string email, Guid organizationId, CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Email == email && u.OrganizationId == organizationId, cancellationToken);
    }

    public async Task<IEnumerable<User>> GetByOrganizationAsync(Guid organizationId, CancellationToken cancellationToken = default)
    {
        return await GetByOrganizationIdAsync(organizationId, cancellationToken);
    }

    public async Task<IEnumerable<User>> GetByOrganizationIdAsync(Guid organizationId, CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .Where(u => u.OrganizationId == organizationId)
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .OrderBy(u => u.FirstName)
            .ThenBy(u => u.LastName)
            .ToListAsync(cancellationToken);
    }

    public async Task<User> CreateAsync(User user, string password, CancellationToken cancellationToken = default)
    {
        return await CreateUserAsync(user, password, cancellationToken);
    }

    public async Task<User> CreateUserAsync(User user, string password, CancellationToken cancellationToken = default)
    {
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);
        user.PasswordChangedAt = DateTime.UtcNow;
        
        var result = await base.CreateAsync(user, cancellationToken);
        
        _logger.LogInformation("Created user {Email} for organization {OrganizationId}", 
            user.Email, user.OrganizationId);
        
        return result;
    }

    /// <summary>
    /// Create user with role assignment
    /// </summary>
    public async Task<User> CreateUserWithRoleAsync(User user, string password, string roleName, CancellationToken cancellationToken = default)
    {
        // Create the user first
        var createdUser = await CreateUserAsync(user, password, cancellationToken);
        
        // Find the role
        var role = await _context.Roles.FirstOrDefaultAsync(r => r.Name == roleName, cancellationToken);
        if (role == null)
        {
            _logger.LogWarning("Role {RoleName} not found when creating user {Email}", roleName, user.Email);
            return createdUser;
        }

        // Assign the role
        await AssignRoleToUserAsync(createdUser.Id, role.Id, cancellationToken);
        
        return createdUser;
    }

    /// <summary>
    /// Assign a role to a user
    /// </summary>
    public async Task AssignRoleToUserAsync(Guid userId, Guid roleId, CancellationToken cancellationToken = default)
    {
        // Check if user already has this role
        var existingUserRole = await _context.UserRoles
            .FirstOrDefaultAsync(ur => ur.UserId == userId && ur.RoleId == roleId, cancellationToken);
        
        if (existingUserRole != null)
        {
            _logger.LogInformation("User {UserId} already has role {RoleId}", userId, roleId);
            return;
        }

        var userRole = new UserRole
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            RoleId = roleId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.UserRoles.Add(userRole);
        await _context.SaveChangesAsync(cancellationToken);
        
        _logger.LogInformation("Assigned role {RoleId} to user {UserId}", roleId, userId);
    }

    /// <summary>
    /// Remove a role from a user
    /// </summary>
    public async Task RemoveRoleFromUserAsync(Guid userId, Guid roleId, CancellationToken cancellationToken = default)
    {
        var userRole = await _context.UserRoles
            .FirstOrDefaultAsync(ur => ur.UserId == userId && ur.RoleId == roleId, cancellationToken);
        
        if (userRole != null)
        {
            _context.UserRoles.Remove(userRole);
            await _context.SaveChangesAsync(cancellationToken);
            
            _logger.LogInformation("Removed role {RoleId} from user {UserId}", roleId, userId);
        }
    }

    /// <summary>
    /// Get all roles assigned to a user
    /// </summary>
    public async Task<IEnumerable<Role>> GetUserRolesAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.UserRoles
            .Where(ur => ur.UserId == userId)
            .Include(ur => ur.Role)
            .Select(ur => ur.Role)
            .ToListAsync(cancellationToken);
    }

    public override async Task<User> UpdateAsync(User user, CancellationToken cancellationToken = default)
    {
        var result = await base.UpdateAsync(user, cancellationToken);
        
        _logger.LogInformation("Updated user {Email} with ID {UserId}", user.Email, user.Id);
        
        return result;
    }

    public override async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await base.DeleteAsync(id, cancellationToken);
        
        _logger.LogInformation("Deleted user {UserId}", id);
    }

    public async Task<bool> ValidatePasswordAsync(User user, string password, CancellationToken cancellationToken = default)
    {
        return await Task.FromResult(BCrypt.Net.BCrypt.Verify(password, user.PasswordHash));
    }

    public async Task<bool> ChangePasswordAsync(Guid userId, string currentPassword, string newPassword, CancellationToken cancellationToken = default)
    {
        var user = await GetByIdAsync(userId, cancellationToken);
        if (user == null) return false;
        
        if (!await ValidatePasswordAsync(user, currentPassword, cancellationToken))
            return false;
        
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
        user.PasswordChangedAt = DateTime.UtcNow;
        
        await UpdateAsync(user, cancellationToken);
        
        _logger.LogInformation("Changed password for user {UserId}", userId);
        
        return true;
    }

    public async Task<bool> ChangePasswordAsync(Guid userId, string newPassword, CancellationToken cancellationToken = default)
    {
        var user = await GetByIdAsync(userId, cancellationToken);
        if (user == null) return false;

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
        user.PasswordChangedAt = DateTime.UtcNow;
        
        await UpdateAsync(user, cancellationToken);
        
        _logger.LogInformation("Changed password for user {UserId}", userId);
        
        return true;
    }

    public async Task<string> GenerateEmailConfirmationTokenAsync(User user, CancellationToken cancellationToken = default)
    {
        var token = Guid.NewGuid().ToString();
        user.EmailConfirmationToken = token;
        await UpdateAsync(user, cancellationToken);
        return token;
    }

    public async Task<bool> ConfirmEmailAsync(User user, string token, CancellationToken cancellationToken = default)
    {
        if (user.EmailConfirmationToken != token)
            return false;
        
        user.EmailConfirmed = true;
        user.EmailConfirmationToken = null;
        user.Status = UserStatus.Active;
        
        await UpdateAsync(user, cancellationToken);
        return true;
    }

    public async Task<string> GeneratePasswordResetTokenAsync(User user, CancellationToken cancellationToken = default)
    {
        var token = Guid.NewGuid().ToString();
        user.PasswordResetToken = token;
        user.PasswordResetTokenExpiry = DateTime.UtcNow.AddHours(1); // Token expires in 1 hour
        
        await UpdateAsync(user, cancellationToken);
        
        _logger.LogInformation("Generated password reset token for user {UserId}", user.Id);
        
        return token;
    }

    public async Task<bool> ValidatePasswordResetTokenAsync(User user, string token, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(user.PasswordResetToken) || 
            user.PasswordResetToken != token ||
            user.PasswordResetTokenExpiry == null ||
            user.PasswordResetTokenExpiry < DateTime.UtcNow)
        {
            return false;
        }

        return true;
    }

    public async Task ClearPasswordResetTokenAsync(User user, CancellationToken cancellationToken = default)
    {
        user.PasswordResetToken = null;
        user.PasswordResetTokenExpiry = null;
        
        await UpdateAsync(user, cancellationToken);
        
        _logger.LogInformation("Cleared password reset token for user {UserId}", user.Id);
    }

    public async Task<bool> IsEmailUniqueAsync(string email, Guid organizationId, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var query = _context.Users.Where(u => u.Email == email && u.OrganizationId == organizationId);
        if (excludeId.HasValue)
            query = query.Where(u => u.Id != excludeId.Value);
        
        return !await query.AnyAsync(cancellationToken);
    }
}