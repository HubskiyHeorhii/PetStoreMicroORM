using PetStoreMicroORM.Models.Entities;
using PetStoreMicroORM.Repositories.Interfaces;
using PetStoreMicroORM.Services.Interfaces;

namespace PetStoreMicroORM.Services.Implementations;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IOrderItemRepository _orderItemRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IProductRepository _productRepository;

    public OrderService(
        IOrderRepository orderRepository,
        IOrderItemRepository orderItemRepository,
        ICustomerRepository customerRepository,
        IProductRepository productRepository)
    {
        _orderRepository = orderRepository;
        _orderItemRepository = orderItemRepository;
        _customerRepository = customerRepository;
        _productRepository = productRepository;
    }

    public Task<IEnumerable<Order>> GetAllAsync()
    {
        return _orderRepository.GetAllAsync();
    }

    public Task<Order?> GetByIdAsync(int id)
    {
        if (id <= 0)
            return Task.FromResult<Order?>(null);

        return _orderRepository.GetByIdAsync(id);
    }

    public Task<IEnumerable<OrderItem>> GetItemsByOrderIdAsync(int orderId)
    {
        if (orderId <= 0)
            throw new ArgumentException("Некоректний номер замовлення.");

        return _orderItemRepository.GetByOrderIdAsync(orderId);
    }

    public Task<IEnumerable<Customer>> GetCustomersAsync()
    {
        return _customerRepository.GetAllAsync();
    }

    public Task<IEnumerable<Product>> GetProductsAsync()
    {
        return _productRepository.GetAllAsync();
    }

    public async Task<int> CreateAsync(
        Order order,
        IEnumerable<OrderItem> items)
    {
        ArgumentNullException.ThrowIfNull(order);

        var customer = await ValidateOrderAsync(order);
        var normalizedItems = await ValidateAndNormalizeItemsAsync(items);

        // Знижка береться з БД, а не з надісланого значення форми.
        order.DiscountPercent = customer.DiscountPercent;

        return await _orderRepository.CreateWithItemsAsync(
            order,
            normalizedItems);
    }

    public async Task<bool> UpdateAsync(
        Order order,
        IEnumerable<OrderItem> items)
    {
        ArgumentNullException.ThrowIfNull(order);

        if (order.Id <= 0)
            return false;

        var existingOrder = await _orderRepository.GetByIdAsync(order.Id);

        if (existingOrder == null)
            return false;

        // Завершені та скасовані замовлення редагувати не можна.
        if (existingOrder.Status == "Completed" ||
            existingOrder.Status == "Cancelled")
            return false;

        // Статус змінюється виключно через UpdateStatusAsync.
        order.Status = existingOrder.Status;

        var customer = await ValidateOrderAsync(order);
        var normalizedItems = await ValidateAndNormalizeItemsAsync(items);

        order.DiscountPercent = customer.DiscountPercent;

        return await _orderRepository.UpdateWithItemsAsync(
            order,
            normalizedItems);
    }
    public async Task<bool> DeleteAsync(int id)
    {
        if (id <= 0)
            return false;

        return await _orderRepository.DeleteWithItemsAsync(id);
    }

    private async Task<Customer> ValidateOrderAsync(Order order)
    {
        if (order.CustomerId <= 0)
            throw new ArgumentException("Необхідно вибрати покупця.");

        var customer = await _customerRepository.GetByIdAsync(order.CustomerId);

        if (customer == null)
            throw new ArgumentException("Вибраного покупця не знайдено.");

        if (string.IsNullOrWhiteSpace(order.Status))
            throw new ArgumentException("Статус замовлення обов'язковий.");

        if (order.Status.Length > 30)
            throw new ArgumentException("Статус не може перевищувати 30 символів.");

        if (order.OrderDate == default)
            order.OrderDate = DateTime.Now;

        return customer;
    }

    
private async Task<List<OrderItem>> ValidateAndNormalizeItemsAsync(
    IEnumerable<OrderItem> items)
{
    ArgumentNullException.ThrowIfNull(items);

    var inputItems = items.ToList();

    if (inputItems.Count == 0)
        throw new ArgumentException("Додайте хоча б один товар до замовлення.");

    if (inputItems.Any(x => x.ProductId <= 0))
        throw new ArgumentException("Необхідно вибрати товар для кожної позиції.");

    if (inputItems.Any(x => x.Quantity <= 0))
        throw new ArgumentException("Кількість товару повинна бути більшою за нуль.");

    var normalizedItems = inputItems
        .GroupBy(x => x.ProductId)
        .Select(group => new OrderItem
        {
            ProductId = group.Key,
            Quantity = group.Sum(x => x.Quantity)
        })
        .ToList();

    foreach (var item in normalizedItems)
    {
        var product = await _productRepository.GetByIdAsync(item.ProductId);

        if (product == null)
        {
            throw new ArgumentException(
                "Один із вибраних товарів більше не існує. Оновіть список товарів.");
        }
    }

    return normalizedItems;
}
    public async Task<bool> UpdateStatusAsync(int id, string status)
    {
        if (id <= 0)
            return false;

        var order = await _orderRepository.GetByIdAsync(id);

        if (order == null)
            return false;

        var allowedTransitions = new Dictionary<string, string[]>
        {
            ["New"] = ["Processing", "Cancelled"],
            ["Processing"] = ["Completed", "Cancelled"]
        };

        if (!allowedTransitions.TryGetValue(
            order.Status, out var allowedStatuses))
            return false;

        if (!allowedStatuses.Contains(status))
            return false;

        return await _orderRepository.UpdateStatusAsync(id, status);
    }
}