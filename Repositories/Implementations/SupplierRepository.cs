using Dapper;
using PetStoreMicroORM.Data;
using PetStoreMicroORM.Models.Entities;
using PetStoreMicroORM.Repositories.Interfaces;

namespace PetStoreMicroORM.Repositories.Implementations;

public class SupplierRepository : ISupplierRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public SupplierRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<Supplier>> GetAllAsync(string? search = null)
    {
        const string sql = """
            SELECT
                id AS "Id",
                name AS "Name",
                phone AS "Phone",
                email AS "Email",
                address AS "Address"
            FROM suppliers
            WHERE (@Search IS NULL
                OR name ILIKE '%' || @Search || '%'
                OR email ILIKE '%' || @Search || '%')
            ORDER BY name;
            """;

        await using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryAsync<Supplier>(sql, new { Search = search });
    }

    public async Task<Supplier?> GetByIdAsync(int id)
    {
        const string sql = """
            SELECT
                id AS "Id",
                name AS "Name",
                phone AS "Phone",
                email AS "Email",
                address AS "Address"
            FROM suppliers
            WHERE id = @Id;
            """;

        await using var connection = _connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<Supplier>(sql, new { Id = id });
    }

    public async Task<int> AddAsync(Supplier supplier)
    {
        const string sql = """
            INSERT INTO suppliers (name, phone, email, address)
            VALUES (@Name, @Phone, @Email, @Address)
            RETURNING id;
            """;

        await using var connection = _connectionFactory.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, supplier);
    }

    public async Task<bool> UpdateAsync(Supplier supplier)
    {
        const string sql = """
            UPDATE suppliers
            SET name = @Name,
                phone = @Phone,
                email = @Email,
                address = @Address
            WHERE id = @Id;
            """;

        await using var connection = _connectionFactory.CreateConnection();
        return await connection.ExecuteAsync(sql, supplier) > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = "DELETE FROM suppliers WHERE id = @Id;";

        await using var connection = _connectionFactory.CreateConnection();
        return await connection.ExecuteAsync(sql, new { Id = id }) > 0;
    }
}
