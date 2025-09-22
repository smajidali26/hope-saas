using Hope.Core.Entities;

namespace Hope.Application.Common.Interfaces.Core;

/// <summary>
/// Guest service interface for guest operations
/// </summary>
public interface IGuestService : IService<Guest>
{
    Task<Guest?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<Guest?> GetByPhoneNumberAsync(string phoneNumber, CancellationToken cancellationToken = default);
    Task<Guest?> GetByPassportNumberAsync(string passportNumber, CancellationToken cancellationToken = default);
    Task<IEnumerable<Guest>> GetByTypeAsync(GuestType type, CancellationToken cancellationToken = default);
    Task<IEnumerable<Guest>> GetVipGuestsAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Guest>> SearchByNameAsync(string firstName, string lastName, CancellationToken cancellationToken = default);
    Task<bool> IsEmailUniqueAsync(string email, Guid? excludeId = null, CancellationToken cancellationToken = default);
}