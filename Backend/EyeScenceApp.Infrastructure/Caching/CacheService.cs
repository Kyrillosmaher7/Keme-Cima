
using EyeScenceApp.Application.IServices;
using Microsoft.Extensions.Caching.Hybrid;

namespace EyeScenceApp.Infrastructure.Caching;

/// <summary>
/// Provides a centralized caching implementation using HybridCache.
/// Supports distributed Redis caching, local memory caching,
/// expiration policies, and tag-based invalidation.
/// </summary>
public class CacheService : ICacheService
{
    private readonly HybridCache _hybridCache;

    public CacheService(HybridCache hybridCache)
    {
        _hybridCache = hybridCache;
    }

    /// <summary>
    /// Retrieves an item from the cache.
    /// If the item does not exist, executes the factory,
    /// stores the result, and returns it.
    /// </summary>
    public async Task<T> GetOrCreateAsync<T>(string key,
        Func<CancellationToken, ValueTask<T>> factory,
        TimeSpan? expiration = null,
        IEnumerable<string>? tags = null,
        CancellationToken cancellationToken = default)
    {
        var options = new HybridCacheEntryOptions
        {
            Expiration = expiration
        };

        return await _hybridCache.GetOrCreateAsync(
            key,
            factory,
            options,
            tags,
            cancellationToken);
    }

    /// <summary>
    /// Removes an item from the cache using its key.
    /// </summary>
    public async ValueTask RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        await _hybridCache.RemoveAsync(key, cancellationToken);
    }

    /// <summary>
    /// Removes all cache entries associated with a tag.
    /// </summary>
    public async ValueTask RemoveByTagAsync(string tag, CancellationToken cancellationToken = default)
    {
        await _hybridCache.RemoveByTagAsync(tag, cancellationToken);
    }
}
