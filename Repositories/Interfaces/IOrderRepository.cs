using PetStoreMicroORM.Models.Entities;

namespace PetStoreMicroORM.Repositories.Interfaces;

public interface IOrderRepository
{
    Task<IEnumerable<Order>> GetAllAsync();
    Task<Order?> GetByIdAsync(int id);

    Task<int> CreateWithItemsAsync(
        Order order,
        IReadOnlyCollection<OrderItem> items);

    Task<bool> UpdateWithItemsAsync(
        Order order,
        IReadOnlyCollection<OrderItem> items);

    Task<bool> DeleteWithItemsAsync(int id);

    Task<bool> UpdateStatusAsync(int id, string status);
}
