using Hope.Application.Common.Interfaces;
using Hope.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace Hope.Infrastructure.Services;

/// <summary>
/// Enhanced caching service for improved performance
/// </summary>
public class CachingService : ICachingService
{
    private readonly IMemoryCache _memoryCache;
    private readonly ILogger<CachingService> _logger;
    private readonly TimeSpan _defaultExpiration = TimeSpan.FromMinutes(30);
    
    // Statistics tracking
    private int _totalHits = 0;
    private int _totalMisses = 0;
    private int _totalSets = 0;
    private int _totalRemovals = 0;
    private DateTime _lastAccessAt = DateTime.UtcNow;

    public CachingService(IMemoryCache memoryCache, ILogger<CachingService> logger)
    {
        _memoryCache = memoryCache;
        _logger = logger;
    }

    public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
    {
        try
        {
            _lastAccessAt = DateTime.UtcNow;
            
            if (_memoryCache.TryGetValue(key, out T? value))
            {
                Interlocked.Increment(ref _totalHits);
                _logger.LogDebug("Cache hit for key: {Key}", key);
                return value;
            }

            Interlocked.Increment(ref _totalMisses);
            _logger.LogDebug("Cache miss for key: {Key}", key);
            return default;
        }
        catch (Exception ex)
        {
            Interlocked.Increment(ref _totalMisses);
            _logger.LogError(ex, "Error retrieving from cache for key: {Key}", key);
            return default;
        }
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan? expiration = null, CancellationToken cancellationToken = default)
    {
        try
        {
            _lastAccessAt = DateTime.UtcNow;
            
            var options = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expiration ?? _defaultExpiration,
                SlidingExpiration = TimeSpan.FromMinutes(5),
                Priority = CacheItemPriority.Normal
            };

            _memoryCache.Set(key, value, options);
            Interlocked.Increment(ref _totalSets);
            _logger.LogDebug("Cached value for key: {Key} with expiration: {Expiration}", key, expiration ?? _defaultExpiration);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error setting cache for key: {Key}", key);
        }
    }

    public async Task RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        try
        {
            _lastAccessAt = DateTime.UtcNow;
            _memoryCache.Remove(key);
            Interlocked.Increment(ref _totalRemovals);
            _logger.LogDebug("Removed cache entry for key: {Key}", key);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing cache for key: {Key}", key);
        }
    }

    public async Task RemoveByPatternAsync(string pattern, CancellationToken cancellationToken = default)
    {
        // Note: Memory cache doesn't support pattern removal by default
        // This would need to be implemented with a custom cache provider
        _logger.LogWarning("Pattern-based cache removal not supported in memory cache: {Pattern}", pattern);
    }

    public async Task<T> GetOrSetAsync<T>(string key, Func<Task<T>> factory, TimeSpan? expiration = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(factory);
        
        try
        {
            // Try to get from cache first
            var cachedValue = await GetAsync<T>(key, cancellationToken);
            if (cachedValue != null)
            {
                return cachedValue;
            }

            // If not in cache, execute factory function
            var value = await factory();
            
            // Store in cache
            if (value != null)
            {
                await SetAsync(key, value, expiration, cancellationToken);
            }

            return value;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in GetOrSetAsync for key: {Key}", key);
            
            // Fall back to executing factory function without caching
            return await factory();
        }
    }

    public async Task<bool> ExistsAsync(string key, CancellationToken cancellationToken = default)
    {
        try
        {
            _lastAccessAt = DateTime.UtcNow;
            return await Task.FromResult(_memoryCache.TryGetValue(key, out _));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking cache existence for key: {Key}", key);
            return false;
        }
    }

    public CacheStatistics GetStatistics()
    {
        return new CacheStatistics
        {
            TotalHits = _totalHits,
            TotalMisses = _totalMisses,
            TotalSets = _totalSets,
            TotalRemovals = _totalRemovals,
            LastAccessAt = _lastAccessAt
        };
    }
}