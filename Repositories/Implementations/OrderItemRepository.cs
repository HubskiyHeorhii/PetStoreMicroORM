using Dapper;
using PetStoreMicroORM.Data;
using PetStoreMicroORM.Models.Entities;
using PetStoreMicroORM.Repositories.Interfaces;

namespace PetStoreMicroORM.Repositories.Implementations;

public class OrderItemRepository : IOrderItemRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public OrderItemRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<OrderItem>> GetAllAsync()
    {
        const string sql = """
            SELECT
                oi.id AS "Id",
                oi.order_id AS "OrderId",
                oi.product_id AS "ProductId",
                oi.quantity AS "Quantity",
                oi.unit_price AS "UnitPrice",
                p.name AS "ProductName"
            FROM order_items oi
            INNER JOIN products p ON p.id = oi.product_id
            ORDER BY oi.order_id, p.name;
            """;

        await using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryAsync<OrderItem>(sql);
    }

    public async Task<IEnumerable<OrderItem>> GetByOrderIdAsync(int orderId)
    {
        const string sql = """
            SELECT
                oi.id AS "Id",
                oi.order_id AS "OrderId",
                oi.product_id AS "ProductId",
                oi.quantity AS "Quantity",
                oi.unit_price AS "UnitPrice",
                p.name AS "ProductName"
            FROM order_items oi
            INNER JOIN products p ON p.id = oi.product_id
            WHERE oi.order_id = @OrderId
            ORDER BY p.name;
            """;

        await using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryAsync<OrderItem>(sql, new { OrderId = orderId });
    }

    public async Task<OrderItem?> GetByIdAsync(int id)
    {
        const string sql = """
            SELECT
                oi.id AS "Id",
                oi.order_id AS "OrderId",
                oi.product_id AS "ProductId",
                oi.quantity AS "Quantity",
                oi.unit_price AS "UnitPrice",
                p.name AS "ProductName"
            FROM order_items oi
            INNER JOIN products p ON p.id = oi.product_id
            WHERE oi.id = @Id;
            """;

        await using var connection = _connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<OrderItem>(sql, new { Id = id });
    }

    public async Task<int> AddAsync(OrderItem item)
    {
        const string sql = """
            INSERT INTO order_items (order_id, product_id, quantity, unit_price)
            VALUES (@OrderId, @ProductId, @Quantity, @UnitPrice)
            RETURNING id;
            """;

        await using var connection = _connectionFactory.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, item);
    }

    public async Task<bool> UpdateAsync(OrderItem item)
    {
        const string sql = """
            UPDATE order_items
            SET order_id = @OrderId,
                product_id = @ProductId,
                quantity = @Quantity,
                unit_price = @UnitPrice
            WHERE id = @Id;
            """;

        await using var connection = _connectionFactory.CreateConnection();
        return await connection.ExecuteAsync(sql, item) > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = "DELETE FROM order_items WHERE id = @Id;";

        await using var connection = _connectionFactory.CreateConnection();
        return await connection.ExecuteAsync(sql, new { Id = id }) > 0;
    }
}
