using PetStoreMicroORM.Models.Entities;

namespace PetStoreMicroORM.Services.Interfaces;

public interface IDeliveryService
{
    Task<IEnumerable<Delivery>> GetAllAsync();
    Task<Delivery?> GetByIdAsync(int id);
    Task<int> CreateAsync(Delivery delivery);
    Task<bool> UpdateAsync(Delivery delivery);
    Task<bool> DeleteAsync(int id);
}
