namespace SalesAnalytics.Services
{
    using CsvHelper;
    using SalesAnalytics.Caching;
    using SalesAnalytics.DTOs;
    using SalesAnalytics.Repositories;
    using System.Globalization;

    public class CsvDataLoaderService
    {
        private readonly IConfiguration _config;
        private readonly ILogger<CsvDataLoaderService> _logger;
        private readonly DataRefreshLogRepository _logRepo;
        private readonly CsvBatchInserter _batchInserter;
        private readonly CacheInvalidationService _cacheInvalidationService;


        public CsvDataLoaderService(
            IConfiguration config,
            ILogger<CsvDataLoaderService> logger,
            DataRefreshLogRepository logRepo,
            CsvBatchInserter batchInserter,
            CacheInvalidationService cacheInvalidationService)
        {
            _config = config;
            _logger = logger;
            _logRepo = logRepo;
            _batchInserter = batchInserter;
            _cacheInvalidationService = cacheInvalidationService;
        }

        public async Task LoadAsync()
        {
            if (!RefreshLock.TryStart())
            {
                _logger.LogWarning("Data refresh already running. Skipping.");
                return;
            }
            try
            {
                var filePath = _config["Csv:FilePath"];
                var batchSize = int.Parse(_config["Csv:BatchSize"]);

                long logId = await _logRepo.StartAsync();
                int processed = 0;

                try
                {
                    using var reader = new StreamReader(filePath);
                    using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

                    var batch = new List<SalesCsvDto>(batchSize);

                    await foreach (var record in csv.GetRecordsAsync<SalesCsvDto>())
                    {
                        batch.Add(record);

                        if (batch.Count >= batchSize)
                        {
                            processed += await _batchInserter.InsertBatchAsync(batch);
                            batch.Clear();
                        }
                    }

                    if (batch.Any())
                        processed += await _batchInserter.InsertBatchAsync(batch);

                    await _logRepo.CompleteAsync(logId, processed);

                    _cacheInvalidationService.ClearAllAsync();

                    _logger.LogInformation(
                        "CSV load completed successfully. Records: {Count}",
                        processed
                    );
                }
                catch (Exception ex)
                {
                    await _logRepo.FailAsync(logId, ex.Message);
                    _logger.LogError(ex, "CSV load failed");
                    throw;
                }
            }
            finally
            {
                RefreshLock.End();
            }
        }

    }
}
