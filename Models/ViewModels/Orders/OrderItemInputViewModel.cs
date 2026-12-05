using System.ComponentModel.DataAnnotations;

namespace PetStoreMicroORM.Models.ViewModels.Orders;

public class OrderItemInputViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Виберіть товар.")]
    public int ProductId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Кількість повинна бути більшою за нуль.")]
    public int Quantity { get; set; } = 1;
}
