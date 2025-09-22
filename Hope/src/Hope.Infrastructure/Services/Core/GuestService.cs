using Hope.Application.Common.Interfaces.Core;
using Hope.Core.Entities;
using Hope.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Hope.Infrastructure.Services.Core;

/// <summary>
/// Guest service implementation with specific guest operations
/// </summary>
public class GuestService : BaseAggregateService<Guest>, IGuestService
{
    public GuestService(HopeDbContext context) : base(context)
    {
    }

    public async Task<Guest?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        
        return await _dbSet
            .Include(g => g.Preferences)
            .Include(g => g.Reservations)
            .ThenInclude(r => r.Room)
            .FirstOrDefaultAsync(g => g.Email == email, cancellationToken);
    }

    public async Task<Guest?> GetByPhoneNumberAsync(string phoneNumber, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(phoneNumber);
        
        return await _dbSet
            .Include(g => g.Preferences)
            .Include(g => g.Reservations)
            .FirstOrDefaultAsync(g => g.PhoneNumber == phoneNumber, cancellationToken);
    }

    public async Task<Guest?> GetByPassportNumberAsync(string passportNumber, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(passportNumber);
        
        return await _dbSet
            .Include(g => g.Preferences)
            .Include(g => g.Reservations)
            .FirstOrDefaultAsync(g => g.PassportNumber == passportNumber, cancellationToken);
    }

    public async Task<IEnumerable<Guest>> GetByTypeAsync(GuestType type, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(g => g.Preferences)
            .Where(g => g.Type == type)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Guest>> GetVipGuestsAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(g => g.Preferences)
            .Where(g => g.IsVip || g.Type == GuestType.VIP)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Guest>> SearchByNameAsync(string firstName, string lastName, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(firstName);
        ArgumentException.ThrowIfNullOrWhiteSpace(lastName);
        
        var firstNameLower = firstName.ToLower();
        var lastNameLower = lastName.ToLower();
        
        return await _dbSet
            .Where(g => g.FirstName.ToLower().Contains(firstNameLower) && 
                       g.LastName.ToLower().Contains(lastNameLower))
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> IsEmailUniqueAsync(string email, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        
        var query = _dbSet.Where(g => g.Email == email);
        if (excludeId.HasValue)
            query = query.Where(g => g.Id != excludeId.Value);
        
        return !await query.AnyAsync(cancellationToken);
    }

    public async Task<IEnumerable<Guest>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(searchTerm);
        
        var searchTermLower = searchTerm.ToLower();
        
        return await _dbSet
            .Where(g => g.FirstName.ToLower().Contains(searchTermLower) ||
                       g.LastName.ToLower().Contains(searchTermLower) ||
                       g.Email.ToLower().Contains(searchTermLower) ||
                       g.PhoneNumber.Contains(searchTerm) ||
                       g.PassportNumber.ToLower().Contains(searchTermLower))
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Guest>> GetByNationalityAsync(string nationality, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nationality);
        
        return await _dbSet
            .Where(g => g.Nationality == nationality)
            .ToListAsync(cancellationToken);
    }

    public override async Task<Guest?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(g => g.Preferences)
            .Include(g => g.Reservations)
            .ThenInclude(r => r.Room)
            .ThenInclude(r => r.Hotel)
            .FirstOrDefaultAsync(g => g.Id == id, cancellationToken);
    }
}