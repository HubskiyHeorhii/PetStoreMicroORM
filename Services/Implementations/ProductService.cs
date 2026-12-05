using PetStoreMicroORM.Models.Entities;
using PetStoreMicroORM.Repositories.Interfaces;
using PetStoreMicroORM.Services.Interfaces;

namespace PetStoreMicroORM.Services.Implementations;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<IEnumerable<Product>> GetAllAsync(
        string? search = null,
        int? categoryId = null)
    {
        if (categoryId.HasValue && categoryId.Value <= 0)
            categoryId = null;

        search = NormalizeSearch(search);

        return await _productRepository.GetAllAsync(search, categoryId);
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        if (id <= 0)
            return null;

        return await _productRepository.GetByIdAsync(id);
    }

    public async Task<int> CreateAsync(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);

        ValidateProduct(product);

        return await _productRepository.AddAsync(product);
    }

    public async Task<bool> UpdateAsync(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);

        if (product.Id <= 0)
            return false;

        ValidateProduct(product);

        return await _productRepository.UpdateAsync(product);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        if (id <= 0)
            return false;

        return await _productRepository.DeleteAsync(id);
    }

    private static string? NormalizeSearch(string? search)
    {
        return string.IsNullOrWhiteSpace(search)
            ? null
            : search.Trim();
    }

    private static void ValidateProduct(Product product)
    {
        if (string.IsNullOrWhiteSpace(product.Name))
            throw new ArgumentException("Назва товару обов'язкова.");

        if (product.Name.Length > 100)
            throw new ArgumentException("Назва товару не може перевищувати 100 символів.");

        if (product.Price <= 0)
            throw new ArgumentException("Ціна товару повинна бути більшою за нуль.");

        if (product.StockQuantity < 0)
            throw new ArgumentException("Кількість товару не може бути від'ємною.");

        if (string.IsNullOrWhiteSpace(product.AnimalType))
            throw new ArgumentException("Тип тварини обов'язковий.");

        if (product.AnimalType.Length > 30)
            throw new ArgumentException("Тип тварини не може перевищувати 30 символів.");

        if (product.CategoryId <= 0)
            throw new ArgumentException("Необхідно вибрати категорію товару.");
    }
}
