using Dapper;
using PetStoreMicroORM.Data;
using PetStoreMicroORM.Models.Entities;
using PetStoreMicroORM.Repositories.Interfaces;

namespace PetStoreMicroORM.Repositories.Implementations;

public class CustomerRepository : ICustomerRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public CustomerRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<Customer>> GetAllAsync(string? search = null)
    {
        const string sql = """
            SELECT
                id AS "Id",
                full_name AS "FullName",
                phone AS "Phone",
                email AS "Email",
                discount_percent AS "DiscountPercent"
            FROM customers
            WHERE (@Search IS NULL
                OR full_name ILIKE '%' || @Search || '%'
                OR email ILIKE '%' || @Search || '%'
                OR phone ILIKE '%' || @Search || '%')
            ORDER BY full_name;
            """;

        await using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryAsync<Customer>(sql, new { Search = search });
    }

    public async Task<Customer?> GetByIdAsync(int id)
    {
        const string sql = """
            SELECT
                id AS "Id",
                full_name AS "FullName",
                phone AS "Phone",
                email AS "Email",
                discount_percent AS "DiscountPercent"
            FROM customers
            WHERE id = @Id;
            """;

        await using var connection = _connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<Customer>(sql, new { Id = id });
    }

    public async Task<int> AddAsync(Customer customer)
    {
        const string sql = """
            INSERT INTO customers
                (full_name, phone, email, discount_percent)
            VALUES
                (@FullName, @Phone, @Email, @DiscountPercent)
            RETURNING id;
            """;

        await using var connection = _connectionFactory.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, customer);
    }

    public async Task<bool> UpdateAsync(Customer customer)
    {
        const string sql = """
            UPDATE customers
            SET full_name = @FullName,
                phone = @Phone,
                email = @Email,
                discount_percent = @DiscountPercent
            WHERE id = @Id;
            """;

        await using var connection = _connectionFactory.CreateConnection();
        return await connection.ExecuteAsync(sql, customer) > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = "DELETE FROM customers WHERE id = @Id;";

        await using var connection = _connectionFactory.CreateConnection();
        return await connection.ExecuteAsync(sql, new { Id = id }) > 0;
    }
}
