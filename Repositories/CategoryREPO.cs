using PetStoreMicroORM.Models;

namespace PetStoreMicroORM.Repositories;

public class CategoryRepository : DapperRepository<Category>
{
    protected override string TableName => "categories";
}