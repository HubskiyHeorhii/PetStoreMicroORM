using System.ComponentModel.DataAnnotations;

namespace PetStoreMicroORM.Models.Entities;

public class Customer : IEntity
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введіть ім'я клієнта")]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введіть номер телефону")]
    [StringLength(30)]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введіть електронну пошту")]
    [EmailAddress(ErrorMessage = "Некоректна електронна пошта")]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;

    [Range(0, 100,
        ErrorMessage = "Знижка повинна бути від 0 до 100")]
    public decimal DiscountPercent { get; set; }
}
