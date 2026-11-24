namespace PetStoreMicroORM.Models;

public class Delivery : IEntity
{
    public int Id { get; set; }
    public DateTime DeliveryDate { get; set; }
    public int Quantity { get; set; }
    public decimal PurchasePrice { get; set; }
    public int SupplierId { get; set; }
    public int ProductId { get; set; }

    public override string ToString()
    {
        return $"ID: {Id} | Дата: {DeliveryDate} | " +
               $"Кількість: {Quantity} | Ціна закупівлі: {PurchasePrice} | " +
               $"Постачальник: {SupplierId} | Товар: {ProductId}";
    }
}