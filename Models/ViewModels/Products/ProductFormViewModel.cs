using System.ComponentModel.DataAnnotations;
using PetStoreMicroORM.Models.Entities;

namespace PetStoreMicroORM.Models.ViewModels.Products;

public class ProductFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введіть назву товару.")]
    [StringLength(100, ErrorMessage = "Назва не може перевищувати 100 символів.")]
    [Display(Name = "Назва товару")]
    public string Name { get; set; } = string.Empty;

    [Range(0.01, 999999999, ErrorMessage = "Ціна повинна бути більшою за нуль.")]
    [Display(Name = "Ціна")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Залишок не може бути від'ємним.")]
    [Display(Name = "Кількість на складі")]
    public int StockQuantity { get; set; }

    [Required(ErrorMessage = "Вкажіть тип тварини.")]
    [StringLength(30)]
    [Display(Name = "Тип тварини")]
    public string AnimalType { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Виберіть категорію.")]
    [Display(Name = "Категорія")]
    public int CategoryId { get; set; }

    public IEnumerable<Category> Categories { get; set; } = [];

    public Product ToEntity()
    {
        return new Product
        {
            Id = Id,
            Name = Name,
            Price = Price,
            StockQuantity = StockQuantity,
            AnimalType = AnimalType,
            CategoryId = CategoryId
        };
    }

    public static ProductFormViewModel FromEntity(
        Product product,
        IEnumerable<Category> categories)
    {
        return new ProductFormViewModel
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            StockQuantity = product.StockQuantity,
            AnimalType = product.AnimalType,
            CategoryId = product.CategoryId,
            Categories = categories
        };
    }
}
