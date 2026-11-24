using PetStoreMicroORM.Models;

namespace PetStoreMicroORM.Repositories;

public class CustomerRepository : DapperRepository<Customer>
{
    protected override string TableName => "customers";
}