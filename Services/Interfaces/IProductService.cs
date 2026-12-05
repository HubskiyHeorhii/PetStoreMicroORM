using PetStoreMicroORM.Models.Entities;

namespace PetStoreMicroORM.Services.Interfaces;

public interface IProductService
{
    Task<IEnumerable<Product>> GetAllAsync(
        string? search = null,
        int? categoryId = null);

    Task<Product?> GetByIdAsync(int id);
    Task<int> CreateAsync(Product product);
    Task<bool> UpdateAsync(Product product);
    Task<bool> DeleteAsync(int id);
}
