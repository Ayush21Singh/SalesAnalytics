using SalesAnalytics.DTOs;
using MySql.Data.MySqlClient;
using Dapper;
using System.Data;

namespace SalesAnalytics.Services
{
    public class CsvBatchInserter
    {
        private readonly MySqlConnection _connection;

        public CsvBatchInserter(MySqlConnection connection)
        {
            _connection = connection;
        }

        public async Task<int> InsertBatchAsync(List<SalesCsvDto> batch)
        {
            if (_connection.State != ConnectionState.Open)
                await _connection.OpenAsync();

            using var tx = await _connection.BeginTransactionAsync();

            try
            {
                foreach (var r in batch)
                {
                    await _connection.ExecuteAsync(
                        @"INSERT INTO customers (customer_id, name, email, address)
                          VALUES (@CustomerId, @CustomerName, @CustomerEmail, @CustomerAddress)
                          ON DUPLICATE KEY UPDATE name = name;",
                        r, tx);

                    await _connection.ExecuteAsync(
                        @"INSERT INTO products (product_id, product_name, category)
                          VALUES (@ProductId, @ProductName, @Category)
                          ON DUPLICATE KEY UPDATE product_name = product_name;",
                        r, tx);

                    await _connection.ExecuteAsync(
                        @"INSERT INTO orders (order_id, customer_id, order_date, region, payment_method, shipping_cost)
                          VALUES (@OrderId, @CustomerId, @DateOfSale, @Region, @PaymentMethod, @ShippingCost)
                          ON DUPLICATE KEY UPDATE order_id = order_id;",
                        r, tx);

                    await _connection.ExecuteAsync(
                        @"INSERT INTO order_items (order_id, product_id, quantity, unit_price, discount)
                          VALUES (@OrderId, @ProductId, @Quantity, @UnitPrice, @Discount);",
                        r, tx);
                }

                await tx.CommitAsync();
                return batch.Count;
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }
    }
}
