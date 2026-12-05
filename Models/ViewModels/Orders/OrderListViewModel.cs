using PetStoreMicroORM.Models.Entities;

namespace PetStoreMicroORM.Models.ViewModels.Orders;

public class OrderListViewModel
{
    public IEnumerable<Order> Orders { get; set; } = [];

    public int TotalOrders { get; set; }
    public decimal TotalRevenue { get; set; }

    public string? SelectedStatus { get; set; }
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
}
