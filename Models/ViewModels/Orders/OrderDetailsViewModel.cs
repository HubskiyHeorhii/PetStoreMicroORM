using PetStoreMicroORM.Models.Entities;

namespace PetStoreMicroORM.Models.ViewModels.Orders;

public class OrderDetailsViewModel
{
    public Order Order { get; set; } = new();

    public IEnumerable<OrderItem> Items { get; set; } = [];

    public decimal Subtotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal Total { get; set; }

    public int TotalItems { get; set; }
}
