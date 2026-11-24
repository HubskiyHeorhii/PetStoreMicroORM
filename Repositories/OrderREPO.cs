using PetStoreMicroORM.Models;

namespace PetStoreMicroORM.Repositories;

public class OrderRepository : DapperRepository<Order>
{
    protected override string TableName => "orders";
}