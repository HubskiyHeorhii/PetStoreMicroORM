using System.ComponentModel.DataAnnotations;
using PetStoreMicroORM.Models.Entities;

namespace PetStoreMicroORM.Models.ViewModels.Suppliers;

public class SupplierFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введіть назву постачальника.")]
    [StringLength(100)]
    [Display(Name = "Назва постачальника")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введіть номер телефону.")]
    [StringLength(30)]
    [Display(Name = "Телефон")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введіть електронну пошту.")]
    [EmailAddress(ErrorMessage = "Некоректна електронна пошта.")]
    [StringLength(100)]
    [Display(Name = "Електронна пошта")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введіть адресу.")]
    [StringLength(200)]
    [Display(Name = "Адреса")]
    public string Address { get; set; } = string.Empty;

    public Supplier ToEntity()
    {
        return new Supplier
        {
            Id = Id,
            Name = Name,
            Phone = Phone,
            Email = Email,
            Address = Address
        };
    }

    public static SupplierFormViewModel FromEntity(Supplier supplier)
    {
        return new SupplierFormViewModel
        {
            Id = supplier.Id,
            Name = supplier.Name,
            Phone = supplier.Phone,
            Email = supplier.Email,
            Address = supplier.Address
        };
    }
}
