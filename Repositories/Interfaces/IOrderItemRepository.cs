using PetStoreMicroORM.Models.Entities;

namespace PetStoreMicroORM.Repositories.Interfaces;

public interface IOrderItemRepository
{
    Task<IEnumerable<OrderItem>> GetAllAsync();
    Task<IEnumerable<OrderItem>> GetByOrderIdAsync(int orderId);
    Task<OrderItem?> GetByIdAsync(int id);
    Task<int> AddAsync(OrderItem item);
    Task<bool> UpdateAsync(OrderItem item);
    Task<bool> DeleteAsync(int id);
}
