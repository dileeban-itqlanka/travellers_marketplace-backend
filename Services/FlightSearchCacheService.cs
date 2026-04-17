using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;

namespace ITQLankaAPI.Services
{
    public class FlightSearchCacheService
    {
        private readonly IMemoryCache _cache;

        public FlightSearchCacheService(IMemoryCache cache)
        {
            _cache = cache;
        }

        public Task CacheFlightSearchAsync(string key, object flightSearchResponse, TimeSpan expiration)
        {
            _cache.Set(key, flightSearchResponse, expiration);
            return Task.CompletedTask;
        }

        public Task<T?> GetCachedFlightSearchAsync<T>(string key)
        {
            _cache.TryGetValue(key, out T? value);
            return Task.FromResult(value);
        }
    }
}