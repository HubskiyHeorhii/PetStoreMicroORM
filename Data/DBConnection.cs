using Npgsql;
using Microsoft.Extensions.Configuration;
using Dapper;

namespace PetStoreMicroORM.Data;

public static class DatabaseConnection
{
    private static readonly IConfiguration Configuration;

    static DatabaseConnection()
    {
        Configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        // Дозволяє Dapper зіставляти snake_case з PascalCase
        DefaultTypeMap.MatchNamesWithUnderscores = true;
    }

    public static NpgsqlConnection GetConnection()
    {
        string connectionString =
            Configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Connection string not found.");

        return new NpgsqlConnection(connectionString);
    }
}