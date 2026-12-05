using System.ComponentModel.DataAnnotations;
using PetStoreMicroORM.Models.Entities;

namespace PetStoreMicroORM.Models.ViewModels.Deliveries;

public class DeliveryFormViewModel
{
    public int Id { get; set; }

    [Display(Name = "Дата поставки")]
    public DateTime DeliveryDate { get; set; } = DateTime.Now;

    [Range(1, int.MaxValue, ErrorMessage = "Кількість повинна бути більшою за нуль.")]
    [Display(Name = "Кількість")]
    public int Quantity { get; set; }

    [Range(0.01, 999999999, ErrorMessage = "Закупівельна ціна повинна бути більшою за нуль.")]
    [Display(Name = "Закупівельна ціна")]
    public decimal PurchasePrice { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Виберіть постачальника.")]
    [Display(Name = "Постачальник")]
    public int SupplierId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Виберіть товар.")]
    [Display(Name = "Товар")]
    public int ProductId { get; set; }

    public IEnumerable<Supplier> Suppliers { get; set; } = [];
    public IEnumerable<Product> Products { get; set; } = [];

    public Delivery ToEntity()
    {
        return new Delivery
        {
            Id = Id,
            DeliveryDate = DeliveryDate,
            Quantity = Quantity,
            PurchasePrice = PurchasePrice,
            SupplierId = SupplierId,
            ProductId = ProductId
        };
    }

    public static DeliveryFormViewModel FromEntity(
        Delivery delivery,
        IEnumerable<Supplier> suppliers,
        IEnumerable<Product> products)
    {
        return new DeliveryFormViewModel
        {
            Id = delivery.Id,
            DeliveryDate = delivery.DeliveryDate,
            Quantity = delivery.Quantity,
            PurchasePrice = delivery.PurchasePrice,
            SupplierId = delivery.SupplierId,
            ProductId = delivery.ProductId,
            Suppliers = suppliers,
            Products = products
        };
    }
}
