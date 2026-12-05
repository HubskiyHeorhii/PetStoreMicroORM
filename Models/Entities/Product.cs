using System.ComponentModel.DataAnnotations;

namespace PetStoreMicroORM.Models.Entities;

public class Product : IEntity
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введіть назву товару")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Range(0.01, 9999999,
        ErrorMessage = "Ціна повинна бути більшою за 0")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue,
        ErrorMessage = "Кількість не може бути від'ємною")]
    public int StockQuantity { get; set; }

    [Required(ErrorMessage = "Вкажіть тип тварини")]
    [StringLength(30)]
    public string AnimalType { get; set; } = string.Empty;

    [Range(1, int.MaxValue,
        ErrorMessage = "Оберіть категорію")]
    public int CategoryId { get; set; }

    // Допоміжне поле для відображення JOIN із categories
    public string? CategoryName { get; set; }
}
