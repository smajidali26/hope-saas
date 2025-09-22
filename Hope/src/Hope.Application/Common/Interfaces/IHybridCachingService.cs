namespace Hope.Application.Common.Interfaces;

/// <summary>
/// Hybrid caching service interface (leverages .NET 9 HybridCache)
/// </summary>
public interface IHybridCachingService
{
    /// <summary>
    /// Gets a value from hybrid cache
    /// </summary>
    Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sets a value in hybrid cache
    /// </summary>
    Task SetAsync<T>(string key, T value, TimeSpan? expiration = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets or sets a value using a factory function
    /// </summary>
    Task<T> GetOrSetAsync<T>(string key, Func<Task<T>> factory, TimeSpan? expiration = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes a value from hybrid cache
    /// </summary>
    Task RemoveAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes values by pattern
    /// </summary>
    Task RemoveByTagAsync(string tag, CancellationToken cancellationToken = default);
}