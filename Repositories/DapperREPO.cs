using Dapper;
using PetStoreMicroORM.Data;
using PetStoreMicroORM.Models;
using System.Reflection;

namespace PetStoreMicroORM.Repositories;

public abstract class DapperRepository<T> : IRepository<T>
    where T : class, IEntity, new()
{
    protected abstract string TableName { get; }

    private static string ToSnakeCase(string name)
    {
        return string.Concat(
            name.Select((c, i) =>
                i > 0 && char.IsUpper(c)
                    ? "_" + char.ToLower(c)
                    : char.ToLower(c).ToString()
            )
        );
    }

    private PropertyInfo[] GetProperties()
    {
        return typeof(T).GetProperties()
            .Where(p => p.Name != "Id")
            .ToArray();
    }

    public IEnumerable<T> GetAll()
    {
        using var connection = DatabaseConnection.GetConnection();

        string sql = $"SELECT * FROM {TableName} ORDER BY id";

        return connection.Query<T>(sql).ToList();
    }

    public T? GetById(int id)
    {
        using var connection = DatabaseConnection.GetConnection();

        string sql = $"SELECT * FROM {TableName} WHERE id = @Id";

        return connection.QueryFirstOrDefault<T>(sql, new { Id = id });
    }

    public int Create(T entity)
    {
        using var connection = DatabaseConnection.GetConnection();

        var properties = GetProperties();

        string columns = string.Join(", ",
            properties.Select(p => ToSnakeCase(p.Name)));

        string parameters = string.Join(", ",
            properties.Select(p => "@" + p.Name));

        string sql = $@"
            INSERT INTO {TableName} ({columns})
            VALUES ({parameters})
            RETURNING id";

        return connection.ExecuteScalar<int>(sql, entity);
    }

    public bool Update(T entity)
    {
        using var connection = DatabaseConnection.GetConnection();

        var properties = GetProperties();

        string setClause = string.Join(", ",
            properties.Select(p =>
                $"{ToSnakeCase(p.Name)} = @{p.Name}"));

        string sql = $@"
            UPDATE {TableName}
            SET {setClause}
            WHERE id = @Id";

        return connection.Execute(sql, entity) > 0;
    }

    public bool Delete(int id)
    {
        using var connection = DatabaseConnection.GetConnection();

        string sql = $"DELETE FROM {TableName} WHERE id = @Id";

        return connection.Execute(sql, new { Id = id }) > 0;
    }
}