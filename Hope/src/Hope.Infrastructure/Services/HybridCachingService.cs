using Hope.Application.Common.Interfaces;
using Hope.Core.Configuration;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace Hope.Infrastructure.Services;

/// <summary>
/// Hybrid caching service implementation using .NET 9 HybridCache
/// </summary>
public class HybridCachingService : IHybridCachingService
{
    private readonly HybridCache _hybridCache;
    private readonly RedisOptions _redisOptions;
    private readonly ILogger<HybridCachingService> _logger;

    public HybridCachingService(
        HybridCache hybridCache,
        IOptions<RedisOptions> redisOptions,
        ILogger<HybridCachingService> logger)
    {
        _hybridCache = hybridCache;
        _redisOptions = redisOptions.Value;
        _logger = logger;
    }

    public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _hybridCache.GetOrCreateAsync<T>(key, factory: async cancel =>
            {
                return default(T);
            }, cancellationToken: cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting cache value for key {Key}", key);
            return default(T);
        }
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan? expiration = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var options = new HybridCacheEntryOptions
            {
                Expiration = expiration ?? TimeSpan.FromMinutes(30),
                LocalCacheExpiration = TimeSpan.FromMinutes(5)
            };

            // Fix: Use the correct SetAsync signature - HybridCache doesn't take options as a separate parameter
            await _hybridCache.SetAsync(key, value, cancellationToken: cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error setting cache value for key {Key}", key);
        }
    }

    public async Task<T> GetOrSetAsync<T>(string key, Func<Task<T>> factory, TimeSpan? expiration = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var options = new HybridCacheEntryOptions
            {
                Expiration = expiration ?? TimeSpan.FromMinutes(30),
                LocalCacheExpiration = TimeSpan.FromMinutes(5)
            };

            // Fix: Use the correct GetOrCreateAsync signature for .NET 9 HybridCache
            return await _hybridCache.GetOrCreateAsync<string, T>(
                key, 
                key, // state parameter
                async (state, cancel) => await factory(), 
                options, 
                tags: null, 
                cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting or setting cache value for key {Key}", key);
            var result = await factory();
            return result;
        }
    }

    public async Task RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        try
        {
            await _hybridCache.RemoveAsync(key, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing cache value for key {Key}", key);
        }
    }

    public async Task RemoveByTagAsync(string tag, CancellationToken cancellationToken = default)
    {
        try
        {
            // HybridCache supports tag-based removal in .NET 9
            await _hybridCache.RemoveByTagAsync(tag, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing cache values by tag {Tag}", tag);
        }
    }
}