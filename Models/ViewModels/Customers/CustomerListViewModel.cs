using PetStoreMicroORM.Models.Entities;

namespace PetStoreMicroORM.Models.ViewModels.Customers;

public class CustomerListViewModel
{
    public IEnumerable<Customer> Customers { get; set; } = [];
    public string? Search { get; set; }
    public int TotalCustomers { get; set; }
}
