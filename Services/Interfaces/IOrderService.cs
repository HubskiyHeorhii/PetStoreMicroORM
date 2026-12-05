using PetStoreMicroORM.Models.Entities;

namespace PetStoreMicroORM.Services.Interfaces;

public interface IOrderService
{
    Task<IEnumerable<Order>> GetAllAsync();
    Task<Order?> GetByIdAsync(int id);

    Task<IEnumerable<OrderItem>> GetItemsByOrderIdAsync(int orderId);
    Task<IEnumerable<Customer>> GetCustomersAsync();
    Task<IEnumerable<Product>> GetProductsAsync();

    Task<int> CreateAsync(
        Order order,
        IEnumerable<OrderItem> items);

    Task<bool> UpdateAsync(
        Order order,
        IEnumerable<OrderItem> items);

    Task<bool> DeleteAsync(int id);

    Task<bool> UpdateStatusAsync(int id, string status);
}
