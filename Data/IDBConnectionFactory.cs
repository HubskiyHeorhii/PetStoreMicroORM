using Npgsql;

namespace PetStoreMicroORM.Data;

public interface IDbConnectionFactory
{
    NpgsqlConnection CreateConnection();
}
