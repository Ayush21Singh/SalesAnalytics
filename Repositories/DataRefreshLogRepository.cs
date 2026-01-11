using MySql.Data.MySqlClient;
using Dapper;

namespace SalesAnalytics.Repositories
{
    public class DataRefreshLogRepository
    {
        private readonly MySqlConnection _connection;

        public DataRefreshLogRepository(MySqlConnection connection)
        {
            _connection = connection;
        }

        public async Task<long> StartAsync()
        {
            var sql = @"INSERT INTO data_refresh_logs (status, started_at)
                    VALUES ('SUCCESS', NOW());
                    SELECT LAST_INSERT_ID();";

            await _connection.OpenAsync();
            return await _connection.ExecuteScalarAsync<long>(sql);
        }

        public async Task CompleteAsync(long id, int records)
        {
            var sql = @"UPDATE data_refresh_logs
                    SET ended_at = NOW(),
                        records_processed = @records
                    WHERE id = @id";

            await _connection.ExecuteAsync(sql, new { id, records });
        }

        public async Task FailAsync(long id, string error)
        {
            var sql = @"UPDATE data_refresh_logs
                    SET status = 'FAILED',
                        ended_at = NOW(),
                        error_message = @error
                    WHERE id = @id";

            await _connection.ExecuteAsync(sql, new { id, error });
        }
    }

}
