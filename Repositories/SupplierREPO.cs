using PetStoreMicroORM.Models;

namespace PetStoreMicroORM.Repositories;

public class SupplierRepository : DapperRepository<Supplier>
{
    protected override string TableName => "suppliers";
}