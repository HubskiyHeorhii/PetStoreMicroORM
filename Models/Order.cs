namespace PetStoreMicroORM.Models;

public class Order : IEntity
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = "";
    public int CustomerId { get; set; }

    public override string ToString()
    {
        return $"ID: {Id} | Дата: {OrderDate} | " +
               $"Статус: {Status} | Покупець: {CustomerId}";
    }
}