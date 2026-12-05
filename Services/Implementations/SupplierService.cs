using PetStoreMicroORM.Models.Entities;
using PetStoreMicroORM.Repositories.Interfaces;
using PetStoreMicroORM.Services.Interfaces;

namespace PetStoreMicroORM.Services.Implementations;

public class SupplierService : ISupplierService
{
    private readonly ISupplierRepository _supplierRepository;

    public SupplierService(ISupplierRepository supplierRepository)
    {
        _supplierRepository = supplierRepository;
    }

    public async Task<IEnumerable<Supplier>> GetAllAsync(string? search = null)
    {
        search = NormalizeSearch(search);
        return await _supplierRepository.GetAllAsync(search);
    }

    public async Task<Supplier?> GetByIdAsync(int id)
    {
        if (id <= 0)
            return null;

        return await _supplierRepository.GetByIdAsync(id);
    }

    public async Task<int> CreateAsync(Supplier supplier)
    {
        ArgumentNullException.ThrowIfNull(supplier);

        ValidateSupplier(supplier);

        return await _supplierRepository.AddAsync(supplier);
    }

    public async Task<bool> UpdateAsync(Supplier supplier)
    {
        ArgumentNullException.ThrowIfNull(supplier);

        if (supplier.Id <= 0)
            return false;

        ValidateSupplier(supplier);

        return await _supplierRepository.UpdateAsync(supplier);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        if (id <= 0)
            return false;

        return await _supplierRepository.DeleteAsync(id);
    }

    private static string? NormalizeSearch(string? search)
    {
        return string.IsNullOrWhiteSpace(search)
            ? null
            : search.Trim();
    }

    private static void ValidateSupplier(Supplier supplier)
    {
        if (string.IsNullOrWhiteSpace(supplier.Name))
            throw new ArgumentException("Назва постачальника обов'язкова.");

        if (supplier.Name.Length > 100)
            throw new ArgumentException("Назва постачальника не може перевищувати 100 символів.");

        if (string.IsNullOrWhiteSpace(supplier.Phone))
            throw new ArgumentException("Номер телефону обов'язковий.");

        if (supplier.Phone.Length > 30)
            throw new ArgumentException("Номер телефону не може перевищувати 30 символів.");

        if (string.IsNullOrWhiteSpace(supplier.Email))
            throw new ArgumentException("Електронна пошта обов'язкова.");

        if (supplier.Email.Length > 100)
            throw new ArgumentException("Електронна пошта не може перевищувати 100 символів.");

        if (string.IsNullOrWhiteSpace(supplier.Address))
            throw new ArgumentException("Адреса постачальника обов'язкова.");

        if (supplier.Address.Length > 200)
            throw new ArgumentException("Адреса постачальника не може перевищувати 200 символів.");
    }
}
