using PetStoreMicroORM.Models.Entities;

namespace PetStoreMicroORM.Repositories.Interfaces;

public interface IDeliveryRepository
{
    Task<IEnumerable<Delivery>> GetAllAsync();
    Task<Delivery?> GetByIdAsync(int id);
    Task<int> AddAsync(Delivery delivery);
    Task<bool> UpdateAsync(Delivery delivery);
    Task<bool> DeleteAsync(int id);
}
