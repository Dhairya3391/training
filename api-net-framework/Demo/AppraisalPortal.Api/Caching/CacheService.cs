// Module: Server-side cache
// Purpose: cache-aside over Redis (StackExchange.Redis) or MemoryCache, chosen by
//          Web.config. Controllers only see GetOrAdd/GetOrAddAsync/Remove.
// Original Author: dhairya

using System;
using System.Configuration;
using System.Diagnostics;
using System.Runtime.Caching;
using System.Threading.Tasks;
using Newtonsoft.Json;
using StackExchange.Redis;

namespace AppraisalPortal.Api
{
    /// <summary>
    /// Cache-aside with one seam and two stores: System.Runtime.Caching (the
    /// .NET Framework default) and Redis when Cache:Provider=redis. If Redis is
    /// unreachable the request falls back to memory instead of failing.
    /// </summary>
    public class CacheService
    {
        private static readonly ObjectCache Memory = MemoryCache.Default;

        private static readonly string Instance =
            ConfigurationManager.AppSettings["Cache:InstanceName"] ?? "appraisal:";

        private static readonly bool RedisEnabled = string.Equals(
            ConfigurationManager.AppSettings["Cache:Provider"], "redis",
            StringComparison.OrdinalIgnoreCase);

        private static readonly Lazy<ConnectionMultiplexer> Redis =
            new Lazy<ConnectionMultiplexer>(ConnectRedis);

        public CacheResult<T> GetOrAdd<T>(string key, TimeSpan ttl, Func<T> factory)
        {
            var redis = TryRedis();
            if (redis != null)
            {
                try
                {
                    var database = redis.GetDatabase();
                    var cached = database.StringGet(Instance + key);
                    if (cached.HasValue)
                    {
                        return Hit(JsonConvert.DeserializeObject<T>((string)cached), "redis");
                    }

                    var value = factory();
                    database.StringSet(Instance + key, JsonConvert.SerializeObject(value), ttl);
                    return Miss(value, "redis");
                }
                catch (Exception exception)
                {
                    Trace.TraceWarning("Redis cache unavailable, using memory. {0}", exception.Message);
                }
            }

            T memoryValue;
            if (TryGetMemory(key, out memoryValue))
            {
                return Hit(memoryValue, "memory");
            }

            return StoreMemory(key, ttl, factory());
        }

        public async Task<CacheResult<T>> GetOrAddAsync<T>(string key, TimeSpan ttl,
            Func<Task<T>> factory)
        {
            var redis = TryRedis();
            if (redis != null)
            {
                try
                {
                    var database = redis.GetDatabase();
                    var cached = await database.StringGetAsync(Instance + key).ConfigureAwait(false);
                    if (cached.HasValue)
                    {
                        return Hit(JsonConvert.DeserializeObject<T>((string)cached), "redis");
                    }

                    var value = await factory().ConfigureAwait(false);
                    await database.StringSetAsync(Instance + key, JsonConvert.SerializeObject(value), ttl)
                        .ConfigureAwait(false);
                    return Miss(value, "redis");
                }
                catch (Exception exception)
                {
                    Trace.TraceWarning("Redis cache unavailable, using memory. {0}", exception.Message);
                }
            }

            T memoryValue;
            if (TryGetMemory(key, out memoryValue))
            {
                return Hit(memoryValue, "memory");
            }

            return StoreMemory(key, ttl, await factory().ConfigureAwait(false));
        }

        public void Remove(string key)
        {
            Memory.Remove(Instance + key);

            var redis = TryRedis();
            if (redis == null)
            {
                return;
            }

            try
            {
                redis.GetDatabase().KeyDelete(Instance + key);
            }
            catch (Exception exception)
            {
                Trace.TraceWarning("Redis cache unavailable, skipped remove. {0}", exception.Message);
            }
        }

        private static ConnectionMultiplexer TryRedis()
        {
            return RedisEnabled ? Redis.Value : null;
        }

        private static ConnectionMultiplexer ConnectRedis()
        {
            try
            {
                return ConnectionMultiplexer.Connect(
                    ConfigurationManager.AppSettings["Cache:RedisConnection"] ?? "localhost:6379");
            }
            catch (Exception exception)
            {
                // shortcut: demo falls back to memory when Redis is down; restart the
                // app after starting Redis so the connection is attempted again.
                Trace.TraceWarning("Redis connection failed, using memory. {0}", exception.Message);
                return null;
            }
        }

        private bool TryGetMemory<T>(string key, out T value)
        {
            var cached = Memory.Get(Instance + key);
            if (cached is T typed)
            {
                value = typed;
                return true;
            }

            value = default(T);
            return false;
        }

        private CacheResult<T> StoreMemory<T>(string key, TimeSpan ttl, T value)
        {
            Memory.Set(Instance + key, value, new CacheItemPolicy
            {
                AbsoluteExpiration = DateTimeOffset.UtcNow.Add(ttl)
            });
            return Miss(value, "memory");
        }

        private static CacheResult<T> Hit<T>(T value, string store)
        {
            return new CacheResult<T> { Value = value, FromCache = true, Store = store };
        }

        private static CacheResult<T> Miss<T>(T value, string store)
        {
            return new CacheResult<T> { Value = value, FromCache = false, Store = store };
        }
    }

    public class CacheResult<T>
    {
        public T Value { get; set; }
        public bool FromCache { get; set; }
        public string Store { get; set; }
    }
}
