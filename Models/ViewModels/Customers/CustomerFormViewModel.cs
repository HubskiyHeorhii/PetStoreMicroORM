using System.ComponentModel.DataAnnotations;
using PetStoreMicroORM.Models.Entities;

namespace PetStoreMicroORM.Models.ViewModels.Customers;

public class CustomerFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введіть ім'я покупця.")]
    [StringLength(100)]
    [Display(Name = "ПІБ покупця")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введіть номер телефону.")]
    [StringLength(30)]
    [Display(Name = "Телефон")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введіть електронну пошту.")]
    [EmailAddress(ErrorMessage = "Некоректна електронна пошта.")]
    [StringLength(100)]
    [Display(Name = "Електронна пошта")]
    public string Email { get; set; } = string.Empty;

    [Range(0, 100, ErrorMessage = "Знижка повинна бути від 0 до 100%.")]
    [Display(Name = "Знижка (%)")]
    public decimal DiscountPercent { get; set; }

    public Customer ToEntity()
    {
        return new Customer
        {
            Id = Id,
            FullName = FullName,
            Phone = Phone,
            Email = Email,
            DiscountPercent = DiscountPercent
        };
    }

    public static CustomerFormViewModel FromEntity(Customer customer)
    {
        return new CustomerFormViewModel
        {
            Id = customer.Id,
            FullName = customer.FullName,
            Phone = customer.Phone,
            Email = customer.Email,
            DiscountPercent = customer.DiscountPercent
        };
    }
}
