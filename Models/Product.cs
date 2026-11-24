namespace PetStoreMicroORM.Models;

public class Product : IEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public string AnimalType { get; set; } = "";
    public int CategoryId { get; set; }

    public override string ToString()
    {
        return $"ID: {Id} | Назва: {Name} | Ціна: {Price} | " +
               $"Кількість: {StockQuantity} | Тварина: {AnimalType} | " +
               $"Категорія: {CategoryId}";
    }
}