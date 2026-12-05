using Dapper;
using PetStoreMicroORM.Data;
using PetStoreMicroORM.Models.Entities;
using PetStoreMicroORM.Repositories.Interfaces;

namespace PetStoreMicroORM.Repositories.Implementations;

public class DeliveryRepository : IDeliveryRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public DeliveryRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<Delivery>> GetAllAsync()
    {
        const string sql = """
            SELECT
                d.id AS "Id",
                d.delivery_date AS "DeliveryDate",
                d.quantity AS "Quantity",
                d.purchase_price AS "PurchasePrice",
                d.supplier_id AS "SupplierId",
                d.product_id AS "ProductId",
                s.name AS "SupplierName",
                p.name AS "ProductName"
            FROM deliveries d
            INNER JOIN suppliers s ON s.id = d.supplier_id
            INNER JOIN products p ON p.id = d.product_id
            ORDER BY d.delivery_date DESC;
            """;

        await using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryAsync<Delivery>(sql);
    }

    public async Task<Delivery?> GetByIdAsync(int id)
    {
        const string sql = """
            SELECT
                d.id AS "Id",
                d.delivery_date AS "DeliveryDate",
                d.quantity AS "Quantity",
                d.purchase_price AS "PurchasePrice",
                d.supplier_id AS "SupplierId",
                d.product_id AS "ProductId",
                s.name AS "SupplierName",
                p.name AS "ProductName"
            FROM deliveries d
            INNER JOIN suppliers s ON s.id = d.supplier_id
            INNER JOIN products p ON p.id = d.product_id
            WHERE d.id = @Id;
            """;

        await using var connection = _connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<Delivery>(sql, new { Id = id });
    }

    public async Task<int> AddAsync(Delivery delivery)
    {
        const string sql = """
            INSERT INTO deliveries
                (delivery_date, quantity, purchase_price, supplier_id, product_id)
            VALUES
                (@DeliveryDate, @Quantity, @PurchasePrice, @SupplierId, @ProductId)
            RETURNING id;
            """;

        await using var connection = _connectionFactory.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, delivery);
    }

    public async Task<bool> UpdateAsync(Delivery delivery)
    {
        const string sql = """
            UPDATE deliveries
            SET delivery_date = @DeliveryDate,
                quantity = @Quantity,
                purchase_price = @PurchasePrice,
                supplier_id = @SupplierId,
                product_id = @ProductId
            WHERE id = @Id;
            """;

        await using var connection = _connectionFactory.CreateConnection();
        return await connection.ExecuteAsync(sql, delivery) > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = "DELETE FROM deliveries WHERE id = @Id;";

        await using var connection = _connectionFactory.CreateConnection();
        return await connection.ExecuteAsync(sql, new { Id = id }) > 0;
    }
}
