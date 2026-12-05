using System.ComponentModel.DataAnnotations;

namespace PetStoreMicroORM.Models.Entities;

public class Supplier : IEntity
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введіть назву постачальника")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введіть номер телефону")]
    [StringLength(30)]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введіть електронну пошту")]
    [EmailAddress(ErrorMessage = "Некоректна електронна пошта")]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введіть адресу")]
    [StringLength(200)]
    public string Address { get; set; } = string.Empty;
}
