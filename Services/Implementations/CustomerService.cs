using PetStoreMicroORM.Models.Entities;
using PetStoreMicroORM.Repositories.Interfaces;
using PetStoreMicroORM.Services.Interfaces;

namespace PetStoreMicroORM.Services.Implementations;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _customerRepository;

    public CustomerService(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public async Task<IEnumerable<Customer>> GetAllAsync(string? search = null)
    {
        search = NormalizeSearch(search);
        return await _customerRepository.GetAllAsync(search);
    }

    public async Task<Customer?> GetByIdAsync(int id)
    {
        if (id <= 0)
            return null;

        return await _customerRepository.GetByIdAsync(id);
    }

    public async Task<int> CreateAsync(Customer customer)
    {
        ArgumentNullException.ThrowIfNull(customer);

        ValidateCustomer(customer);

        return await _customerRepository.AddAsync(customer);
    }

    public async Task<bool> UpdateAsync(Customer customer)
    {
        ArgumentNullException.ThrowIfNull(customer);

        if (customer.Id <= 0)
            return false;

        ValidateCustomer(customer);

        return await _customerRepository.UpdateAsync(customer);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        if (id <= 0)
            return false;

        return await _customerRepository.DeleteAsync(id);
    }

    private static string? NormalizeSearch(string? search)
    {
        return string.IsNullOrWhiteSpace(search)
            ? null
            : search.Trim();
    }

    private static void ValidateCustomer(Customer customer)
    {
        if (string.IsNullOrWhiteSpace(customer.FullName))
            throw new ArgumentException("Ім'я покупця обов'язкове.");

        if (customer.FullName.Length > 100)
            throw new ArgumentException("Ім'я покупця не може перевищувати 100 символів.");

        if (string.IsNullOrWhiteSpace(customer.Phone))
            throw new ArgumentException("Номер телефону обов'язковий.");

        if (customer.Phone.Length > 30)
            throw new ArgumentException("Номер телефону не може перевищувати 30 символів.");

        if (string.IsNullOrWhiteSpace(customer.Email))
            throw new ArgumentException("Електронна пошта обов'язкова.");

        if (customer.Email.Length > 100)
            throw new ArgumentException("Електронна пошта не може перевищувати 100 символів.");

        if (customer.DiscountPercent < 0 || customer.DiscountPercent > 100)
            throw new ArgumentException("Знижка повинна бути в межах від 0 до 100 відсотків.");
    }
}
