using Dapper;
using MySql.Data.MySqlClient;
using System.Data;

namespace SalesAnalytics.Repositories
{
    public class RevenueRepository
    {
        private readonly MySqlConnection _connection;

        public RevenueRepository(MySqlConnection connection)
        {
            _connection = connection;
        }

        public async Task<decimal> GetTotalRevenue(DateTime start, DateTime end)
        {
            const string sql = @"
                SELECT 
                    COALESCE(SUM(oi.quantity * oi.unit_price * (1 - oi.discount)), 0)
                FROM orders o
                JOIN order_items oi ON o.order_id = oi.order_id
                WHERE o.order_date BETWEEN @start AND @end;
            ";

            if (_connection.State != ConnectionState.Open)
                await _connection.OpenAsync();

            return await _connection.ExecuteScalarAsync<decimal>(
                sql, new { start, end });
        }

        public async Task<IEnumerable<(string Key, decimal Revenue)>> 
            GetRevenueByCategory(DateTime start, DateTime end)
        {
            const string sql = @"
                SELECT 
                    p.category AS `Key`,
                    SUM(oi.quantity * oi.unit_price * (1 - oi.discount)) AS Revenue
                FROM orders o
                JOIN order_items oi ON o.order_id = oi.order_id
                JOIN products p ON p.product_id = oi.product_id
                WHERE o.order_date BETWEEN @start AND @end
                GROUP BY p.category;
            ";

            if (_connection.State != ConnectionState.Open)
                await _connection.OpenAsync();

            return await _connection.QueryAsync<(string, decimal)>(
                sql, new { start, end });
        }
    }
}
