using Dapper;
using PetStoreMicroORM.Data;
using PetStoreMicroORM.Models.Entities;
using PetStoreMicroORM.Repositories.Interfaces;

namespace PetStoreMicroORM.Repositories.Implementations;

public class ProductRepository : IProductRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public ProductRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<Product>> GetAllAsync(
        string? search = null,
        int? categoryId = null)
    {
        const string sql = """
            SELECT
                p.id AS "Id",
                p.name AS "Name",
                p.price AS "Price",
                p.stock_quantity AS "StockQuantity",
                p.animal_type AS "AnimalType",
                p.category_id AS "CategoryId",
                c.name AS "CategoryName"
            FROM products p
            INNER JOIN categories c ON c.id = p.category_id
            WHERE (@Search IS NULL OR p.name ILIKE '%' || @Search || '%')
              AND (@CategoryId IS NULL OR p.category_id = @CategoryId)
            ORDER BY p.name;
            """;

        await using var connection = _connectionFactory.CreateConnection();

        return await connection.QueryAsync<Product>(
            sql,
            new { Search = search, CategoryId = categoryId });
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        const string sql = """
            SELECT
                p.id AS "Id",
                p.name AS "Name",
                p.price AS "Price",
                p.stock_quantity AS "StockQuantity",
                p.animal_type AS "AnimalType",
                p.category_id AS "CategoryId",
                c.name AS "CategoryName"
            FROM products p
            INNER JOIN categories c ON c.id = p.category_id
            WHERE p.id = @Id;
            """;

        await using var connection = _connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<Product>(sql, new { Id = id });
    }

    public async Task<int> AddAsync(Product product)
    {
        const string sql = """
            INSERT INTO products
                (name, price, stock_quantity, animal_type, category_id)
            VALUES
                (@Name, @Price, @StockQuantity, @AnimalType, @CategoryId)
            RETURNING id;
            """;

        await using var connection = _connectionFactory.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, product);
    }

    public async Task<bool> UpdateAsync(Product product)
    {
        const string sql = """
            UPDATE products
            SET name = @Name,
                price = @Price,
                stock_quantity = @StockQuantity,
                animal_type = @AnimalType,
                category_id = @CategoryId
            WHERE id = @Id;
            """;

        await using var connection = _connectionFactory.CreateConnection();
        return await connection.ExecuteAsync(sql, product) > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = "DELETE FROM products WHERE id = @Id;";

        await using var connection = _connectionFactory.CreateConnection();
        return await connection.ExecuteAsync(sql, new { Id = id }) > 0;
    }
}
