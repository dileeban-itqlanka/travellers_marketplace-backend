namespace ITQLankaAPI.Services
{
    using Microsoft.Extensions.Caching.Memory;

    public class MyCacheService
    {
        private readonly IMemoryCache _cache;

        public MyCacheService(IMemoryCache cache)
        {
            _cache = cache;
        }

        public string GetCachedValue(string key)
        {
            // Try to retrieve the value from the cache
            if (!_cache.TryGetValue(key, out string value))
            {
                // If the value is not in the cache, set it
                value = "Hello from In-Memory Cache!";
                var cacheEntryOptions = new MemoryCacheEntryOptions()
                    .SetSlidingExpiration(TimeSpan.FromMinutes(5)) // Reset expiration on access
                    .SetAbsoluteExpiration(TimeSpan.FromHours(1)); // Expire after 1 hour

                _cache.Set(key, value, cacheEntryOptions);
            }

            return value;
        }
    }

}
