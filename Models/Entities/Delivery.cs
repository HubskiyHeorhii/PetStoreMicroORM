using System.ComponentModel.DataAnnotations;

namespace PetStoreMicroORM.Models.Entities;

public class Delivery : IEntity
{
    public int Id { get; set; }

    public DateTime DeliveryDate { get; set; }

    [Range(1, int.MaxValue,
        ErrorMessage = "Кількість повинна бути більшою за 0")]
    public int Quantity { get; set; }

    [Range(0.01, 9999999,
        ErrorMessage = "Закупівельна ціна повинна бути більшою за 0")]
    public decimal PurchasePrice { get; set; }

    public int SupplierId { get; set; }

    public int ProductId { get; set; }

    // Допоміжні поля для відображення JOIN
    public string? SupplierName { get; set; }

    public string? ProductName { get; set; }
}
