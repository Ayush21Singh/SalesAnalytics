using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace SalesAnalytics.BackgroundJobs
{
    public class DataRefreshBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<DataRefreshBackgroundService> _logger;
        private readonly IConfiguration _config;

        public DataRefreshBackgroundService(
            IServiceProvider serviceProvider,
            ILogger<DataRefreshBackgroundService> logger,
            IConfiguration config)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
            _config = config;
        }

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            await RunRefreshAsync(stoppingToken);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await Task.Delay(TimeSpan.FromDays(1), stoppingToken);
                    await RunRefreshAsync(stoppingToken);
                }
                catch (TaskCanceledException)
                {
                }
            }
        }

        private async Task RunRefreshAsync(CancellationToken token)
        {
            try
            {
                _logger.LogInformation("Background data refresh started");

                using var scope = _serviceProvider.CreateScope();
                var loader =
                    scope.ServiceProvider.GetRequiredService<
                        Services.CsvDataLoaderService>();

                await loader.LoadAsync();

                _logger.LogInformation("Background data refresh completed");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Background data refresh failed");
            }
        }
    }
}
