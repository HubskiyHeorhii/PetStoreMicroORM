using Dapper;
using PetStoreMicroORM.Data;
using PetStoreMicroORM.Models.Entities;
using PetStoreMicroORM.Repositories.Interfaces;

namespace PetStoreMicroORM.Repositories.Implementations;

public class CategoryRepository : ICategoryRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public CategoryRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<Category>> GetAllAsync()
    {
        const string sql = """
            SELECT id AS "Id",
                   name AS "Name",
                   description AS "Description"
            FROM categories
            ORDER BY name;
            """;

        await using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryAsync<Category>(sql);
    }

    public async Task<Category?> GetByIdAsync(int id)
    {
        const string sql = """
            SELECT id AS "Id",
                   name AS "Name",
                   description AS "Description"
            FROM categories
            WHERE id = @Id;
            """;

        await using var connection = _connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<Category>(sql, new { Id = id });
    }

    public async Task<int> AddAsync(Category category)
    {
        const string sql = """
            INSERT INTO categories (name, description)
            VALUES (@Name, @Description)
            RETURNING id;
            """;

        await using var connection = _connectionFactory.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, category);
    }

    public async Task<bool> UpdateAsync(Category category)
    {
        const string sql = """
            UPDATE categories
            SET name = @Name,
                description = @Description
            WHERE id = @Id;
            """;

        await using var connection = _connectionFactory.CreateConnection();
        return await connection.ExecuteAsync(sql, category) > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = "DELETE FROM categories WHERE id = @Id;";

        await using var connection = _connectionFactory.CreateConnection();
        return await connection.ExecuteAsync(sql, new { Id = id }) > 0;
    }
}
