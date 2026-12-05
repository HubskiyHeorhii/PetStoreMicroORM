using System.ComponentModel.DataAnnotations;

namespace PetStoreMicroORM.Models.Entities;

public class OrderItem : IEntity
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public int ProductId { get; set; }

    [Range(1, int.MaxValue,
        ErrorMessage = "Кількість повинна бути більшою за 0")]
    public int Quantity { get; set; }

    [Range(0.01, 9999999,
        ErrorMessage = "Ціна повинна бути більшою за 0")]
    public decimal UnitPrice { get; set; }

    // Допоміжне поле для відображення назви товару
    public string? ProductName { get; set; }
}
