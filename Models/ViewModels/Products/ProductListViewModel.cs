using PetStoreMicroORM.Models.Entities;

namespace PetStoreMicroORM.Models.ViewModels.Products;

public class ProductListViewModel
{
    public IEnumerable<Product> Products { get; set; } = [];
    public IEnumerable<Category> Categories { get; set; } = [];

    public string? Search { get; set; }
    public int? SelectedCategoryId { get; set; }

    public int TotalProducts { get; set; }
    public int TotalStock { get; set; }
    public decimal TotalInventoryValue { get; set; }
}
