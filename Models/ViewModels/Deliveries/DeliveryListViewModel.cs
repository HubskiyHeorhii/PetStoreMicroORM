using PetStoreMicroORM.Models.Entities;

namespace PetStoreMicroORM.Models.ViewModels.Deliveries;

public class DeliveryListViewModel
{
    public IEnumerable<Delivery> Deliveries { get; set; } = [];

    public int TotalDeliveries { get; set; }
    public int TotalDeliveredQuantity { get; set; }
    public decimal TotalPurchaseCost { get; set; }

    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
}
