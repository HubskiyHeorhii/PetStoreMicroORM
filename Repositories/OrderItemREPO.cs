using PetStoreMicroORM.Models;

namespace PetStoreMicroORM.Repositories;

public class OrderItemRepository : DapperRepository<OrderItem>
{
    protected override string TableName => "order_items";
}