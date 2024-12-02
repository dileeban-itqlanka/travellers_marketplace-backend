using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;
using System.Text;

namespace ITQLankaAPI.Services
{
    public class FlightSearchCacheService
    {
        private readonly IDistributedCache _cache;

        public FlightSearchCacheService(IDistributedCache cache)
        {
            _cache = cache;
        }

        public async Task CacheFlightSearchAsync(string key, object flightSearchResponse, TimeSpan expiration)
        {
            var serializedResponse = JsonSerializer.Serialize(flightSearchResponse);
            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expiration
            };

            await _cache.SetStringAsync(key, serializedResponse, options);
        }

        public async Task<T?> GetCachedFlightSearchAsync<T>(string key)
        {
            var cachedData = await _cache.GetStringAsync(key);
            if (cachedData == null)
                return default;

            return JsonSerializer.Deserialize<T>(cachedData);
        }
    }
}
