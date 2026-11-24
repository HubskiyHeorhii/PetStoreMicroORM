namespace PetStoreMicroORM.Models;

public class OrderItem : IEntity
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    public override string ToString()
    {
        return $"ID: {Id} | Замовлення: {OrderId} | " +
               $"Товар: {ProductId} | Кількість: {Quantity} | " +
               $"Ціна: {UnitPrice}";
    }
}