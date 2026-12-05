using PetStoreMicroORM.Models.Entities;

namespace PetStoreMicroORM.Models.ViewModels.Categories;

public class CategoryListViewModel
{
    public IEnumerable<Category> Categories { get; set; } = [];
    public string? Search { get; set; }
    public int TotalCategories { get; set; }
}
