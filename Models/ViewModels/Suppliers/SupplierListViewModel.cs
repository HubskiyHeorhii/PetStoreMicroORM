using PetStoreMicroORM.Models.Entities;

namespace PetStoreMicroORM.Models.ViewModels.Suppliers;

public class SupplierListViewModel
{
    public IEnumerable<Supplier> Suppliers { get; set; } = [];
    public string? Search { get; set; }
    public int TotalSuppliers { get; set; }
}
