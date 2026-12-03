using Microsoft.Extensions.Caching.Memory;

namespace AppraisalPortal.Api;

/// <summary>
/// Server-side cache demo (cache-aside) backed by the DI IMemoryCache.
/// Process: read -> hit? return cached : miss -> factory -> store -> return.
/// </summary>
public class CacheService(IMemoryCache cache)
{
    public CacheResult<T> GetOrAdd<T>(string key, TimeSpan ttl, Func<T> factory)
    {
        if (cache.TryGetValue(key, out object? cached) && cached is T value)
        {
            return new CacheResult<T> { Value = value, FromCache = true, Store = "memory" };
        }

        var fresh = factory();
        cache.Set(key, fresh, ttl);
        return new CacheResult<T> { Value = fresh, FromCache = false, Store = "memory" };
    }

    public async Task<CacheResult<T>> GetOrAddAsync<T>(string key, TimeSpan ttl, Func<Task<T>> factory)
    {
        if (cache.TryGetValue(key, out object? cached) && cached is T value)
        {
            return new CacheResult<T> { Value = value, FromCache = true, Store = "memory" };
        }

        var fresh = await factory();
        cache.Set(key, fresh, ttl);
        return new CacheResult<T> { Value = fresh, FromCache = false, Store = "memory" };
    }

    public void Remove(string key) => cache.Remove(key);
}

public class CacheResult<T>
{
    public required T Value { get; init; }
    public required bool FromCache { get; init; }
    public required string Store { get; init; }
}
