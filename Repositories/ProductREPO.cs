using PetStoreMicroORM.Models;

namespace PetStoreMicroORM.Repositories;

public class ProductRepository : DapperRepository<Product>
{
    protected override string TableName => "products";
}