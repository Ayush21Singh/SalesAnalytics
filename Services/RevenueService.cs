using Microsoft.Extensions.Caching.Memory;
using SalesAnalytics.Repositories;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace SalesAnalytics.Services
{
    public class RevenueService
    {
        private readonly RevenueRepository _repo;
        private readonly IDistributedCache _cache;
        private readonly IConfiguration _config;

        public RevenueService(
            RevenueRepository repo,
            IDistributedCache cache,
            IConfiguration config)
        {
            _repo = repo;
            _cache = cache;
            _config = config;
        }

        public async Task<decimal> GetTotalRevenue(
            DateTime start, DateTime end)
        {
            var key = $"revenue:total:{start:yyyyMMdd}:{end:yyyyMMdd}";

            var cached = await _cache.GetStringAsync(key);
            if (cached != null)
                return JsonSerializer.Deserialize<decimal>(cached);

            var revenue = await _repo.GetTotalRevenue(start, end);

            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow =
                    TimeSpan.FromMinutes(
                        _config.GetValue<int>("Cache:DefaultTTLMinutes"))
            };

            await _cache.SetStringAsync(
                key,
                JsonSerializer.Serialize(revenue),
                options);

            return revenue;
        }


        public async Task<IEnumerable<object>>
            GetRevenueByCategory(DateTime start, DateTime end)
        {
            var key = $"revenue:category:{start:yyyyMMdd}:{end:yyyyMMdd}";

            var cached = await _cache.GetStringAsync(key);
            if (cached != null)
                return JsonSerializer.Deserialize<List<object>>(cached);

            var data = await _repo.GetRevenueByCategory(start, end);

            var result = data.Select(x => new
            {
                Category = x.Key,
                Revenue = x.Revenue
            }).ToList();

            await _cache.SetStringAsync(
                key,
                JsonSerializer.Serialize(result),
                new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow =
                        TimeSpan.FromMinutes(
                            _config.GetValue<int>("Cache:DefaultTTLMinutes"))
                });

            return result;
        }

    }
}
