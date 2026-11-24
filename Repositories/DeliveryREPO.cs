using PetStoreMicroORM.Models;

namespace PetStoreMicroORM.Repositories;

public class DeliveryRepository : DapperRepository<Delivery>
{
    protected override string TableName => "deliveries";
}