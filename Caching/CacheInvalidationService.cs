using Microsoft.Extensions.Caching.Distributed;

namespace SalesAnalytics.Caching
{
    public class CacheInvalidationService
    {
        private readonly IDistributedCache _cache;

        public CacheInvalidationService(IDistributedCache cache)
        {
            _cache = cache;
        }

        public async Task ClearAllAsync()
        {
        }
    }
}
