using PetStoreMicroORM.Models.Entities;
using PetStoreMicroORM.Repositories.Interfaces;
using PetStoreMicroORM.Services.Interfaces;

namespace PetStoreMicroORM.Services.Implementations;

public class DeliveryService : IDeliveryService
{
    private readonly IDeliveryRepository _deliveryRepository;

    public DeliveryService(IDeliveryRepository deliveryRepository)
    {
        _deliveryRepository = deliveryRepository;
    }

    public async Task<IEnumerable<Delivery>> GetAllAsync()
    {
        return await _deliveryRepository.GetAllAsync();
    }

    public async Task<Delivery?> GetByIdAsync(int id)
    {
        if (id <= 0)
            return null;

        return await _deliveryRepository.GetByIdAsync(id);
    }

    public async Task<int> CreateAsync(Delivery delivery)
    {
        ArgumentNullException.ThrowIfNull(delivery);

        ValidateDelivery(delivery);

        if (delivery.DeliveryDate == default)
            delivery.DeliveryDate = DateTime.Now;

        return await _deliveryRepository.AddAsync(delivery);
    }

    public async Task<bool> UpdateAsync(Delivery delivery)
    {
        ArgumentNullException.ThrowIfNull(delivery);

        if (delivery.Id <= 0)
            return false;

        ValidateDelivery(delivery);

        return await _deliveryRepository.UpdateAsync(delivery);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        if (id <= 0)
            return false;

        return await _deliveryRepository.DeleteAsync(id);
    }

    private static void ValidateDelivery(Delivery delivery)
    {
        if (delivery.Quantity <= 0)
            throw new ArgumentException("Кількість товару в поставці повинна бути більшою за нуль.");

        if (delivery.PurchasePrice <= 0)
            throw new ArgumentException("Закупівельна ціна повинна бути більшою за нуль.");

        if (delivery.SupplierId <= 0)
            throw new ArgumentException("Необхідно вибрати постачальника.");

        if (delivery.ProductId <= 0)
            throw new ArgumentException("Необхідно вибрати товар.");
    }
}
