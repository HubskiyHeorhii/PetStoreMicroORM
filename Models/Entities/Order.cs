using System.ComponentModel.DataAnnotations;

namespace PetStoreMicroORM.Models.Entities;

public class Order : IEntity
{
    public int Id { get; set; }

    public DateTime OrderDate { get; set; }

    [Required(ErrorMessage = "Вкажіть статус замовлення")]
    [StringLength(30)]
    public string Status { get; set; } = string.Empty;

    public int CustomerId { get; set; }

    [Range(0, 100,
        ErrorMessage = "Знижка повинна бути від 0 до 100")]
    public decimal DiscountPercent { get; set; }

    // Допоміжне поле для відображення клієнта
    public string? CustomerName { get; set; }
}
