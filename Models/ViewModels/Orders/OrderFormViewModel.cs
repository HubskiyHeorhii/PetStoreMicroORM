using System.ComponentModel.DataAnnotations;
using PetStoreMicroORM.Models.Entities;

namespace PetStoreMicroORM.Models.ViewModels.Orders;

public class OrderFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Вкажіть дату замовлення.")]
    public DateTime OrderDate { get; set; } = DateTime.Now;

    [Required(ErrorMessage = "Вкажіть статус замовлення.")]
    [StringLength(30)]
    public string Status { get; set; } = "Нове";

    [Range(1, int.MaxValue, ErrorMessage = "Виберіть покупця.")]
    public int CustomerId { get; set; }

    // Значення лише для відображення.
    // Сервіс завжди отримує знижку з БД.
    public decimal DiscountPercent { get; set; }

    public List<OrderItemInputViewModel> Items { get; set; } = [];

    public IEnumerable<Customer> Customers { get; set; } = [];
    public IEnumerable<Product> Products { get; set; } = [];

    public Order ToEntity()
    {
        return new Order
        {
            Id = Id,
            OrderDate = OrderDate,
            Status = Status.Trim(),
            CustomerId = CustomerId
        };
    }

    public IEnumerable<OrderItem> ToOrderItems()
    {
        return Items.Select(item => new OrderItem
        {
            ProductId = item.ProductId,
            Quantity = item.Quantity
        }).ToList();
    }

    public static OrderFormViewModel FromEntity(
        Order order,
        IEnumerable<Customer> customers,
        IEnumerable<Product> products,
        IEnumerable<OrderItem> items)
    {
        return new OrderFormViewModel
        {
            Id = order.Id,
            OrderDate = order.OrderDate,
            Status = order.Status,
            CustomerId = order.CustomerId,
            DiscountPercent = order.DiscountPercent,
            Customers = customers,
            Products = products,
            Items = items.Select(item => new OrderItemInputViewModel
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity
            }).ToList()
        };
    }
}
