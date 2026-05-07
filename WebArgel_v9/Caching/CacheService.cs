using System.Collections.Concurrent;
using Microsoft.Extensions.Caching.Memory;
using WebArgel_v9.Interfaces;

namespace WebArgel_v9.Caching
{
    public class CacheService : ICacheService
    {
        private readonly IMemoryCache _cache;
        private static readonly ConcurrentBag<string> _cacheKeys = new();
        public CacheService(IMemoryCache cache)
        {
            _cache = cache;
        }
        public T GetOrSet<T>(string key, Func<T> getData, TimeSpan? duration = null)
        {
            if (!_cache.TryGetValue(key, out T value))
            {
                value = getData();
                var options = new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = duration ?? TimeSpan.FromMinutes(15)
                };
                _cache.Set(key, value, options);
                _cacheKeys.Add(key);
            }
            return value;
        }
        public void Remove(string key)
        {
            foreach (var ck in _cacheKeys.Where(k => k.StartsWith(key)))
            {
                _cache.Remove(ck);
            }
        }

        public void cleanCache()
        {
            foreach (var ck in _cacheKeys)
            {
                _cache.Remove(ck);
            }
        }
        public IEnumerable<string> GetAllKeys()
        {
            return _cacheKeys.ToArray();
        }

    }
}
