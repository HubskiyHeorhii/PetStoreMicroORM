using PetStoreMicroORM.Models.Entities;
using PetStoreMicroORM.Repositories.Interfaces;
using PetStoreMicroORM.Services.Interfaces;

namespace PetStoreMicroORM.Services.Implementations;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<IEnumerable<Category>> GetAllAsync()
    {
        return await _categoryRepository.GetAllAsync();
    }

    public async Task<Category?> GetByIdAsync(int id)
    {
        if (id <= 0)
            return null;

        return await _categoryRepository.GetByIdAsync(id);
    }

    public async Task<int> CreateAsync(Category category)
    {
        ArgumentNullException.ThrowIfNull(category);

        ValidateCategory(category);

        return await _categoryRepository.AddAsync(category);
    }

    public async Task<bool> UpdateAsync(Category category)
    {
        ArgumentNullException.ThrowIfNull(category);

        if (category.Id <= 0)
            return false;

        ValidateCategory(category);

        return await _categoryRepository.UpdateAsync(category);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        if (id <= 0)
            return false;

        return await _categoryRepository.DeleteAsync(id);
    }

    private static void ValidateCategory(Category category)
    {
        if (string.IsNullOrWhiteSpace(category.Name))
            throw new ArgumentException("Назва категорії обов'язкова.");

        if (category.Name.Length > 50)
            throw new ArgumentException("Назва категорії не може перевищувати 50 символів.");

        if (category.Description?.Length > 200)
            throw new ArgumentException("Опис категорії не може перевищувати 200 символів.");
    }
}
