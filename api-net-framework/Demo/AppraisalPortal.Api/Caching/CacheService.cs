using System;
using System.Runtime.Caching;
using System.Threading.Tasks;

namespace AppraisalPortal.Api
{
    /// <summary>
    /// Server-side cache demo (cache-aside) backed by System.Runtime.Caching,
    /// the .NET Framework counterpart of Core's IMemoryCache.
    /// Read -> hit? return cached : miss -> factory -> store -> return.
    /// </summary>
    public class CacheService
    {
        private readonly ObjectCache _cache = MemoryCache.Default;

        public CacheResult<T> GetOrAdd<T>(string key, TimeSpan ttl, Func<T> factory)
        {
            T cached;
            if (TryGet(key, out cached))
            {
                return Hit(cached);
            }

            return Store(key, ttl, factory());
        }

        public async Task<CacheResult<T>> GetOrAddAsync<T>(string key, TimeSpan ttl, Func<Task<T>> factory)
        {
            T cached;
            if (TryGet(key, out cached))
            {
                return Hit(cached);
            }

            return Store(key, ttl, await factory().ConfigureAwait(false));
        }

        private bool TryGet<T>(string key, out T value)
        {
            var cached = _cache.Get(key);
            if (cached is T typed)
            {
                value = typed;
                return true;
            }

            value = default(T);
            return false;
        }

        private static CacheResult<T> Hit<T>(T value)
        {
            return new CacheResult<T> { Value = value, FromCache = true, Store = "memory" };
        }

        private CacheResult<T> Store<T>(string key, TimeSpan ttl, T value)
        {
            _cache.Set(key, value, new CacheItemPolicy
            {
                AbsoluteExpiration = DateTimeOffset.UtcNow.Add(ttl)
            });
            return new CacheResult<T> { Value = value, FromCache = false, Store = "memory" };
        }

        public void Remove(string key)
        {
            _cache.Remove(key);
        }
    }

    public class CacheResult<T>
    {
        public T Value { get; set; }
        public bool FromCache { get; set; }
        public string Store { get; set; }
    }
}
