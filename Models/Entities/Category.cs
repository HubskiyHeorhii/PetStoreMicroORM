using System.ComponentModel.DataAnnotations;

namespace PetStoreMicroORM.Models.Entities;

public class Category : IEntity
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введіть назву категорії")]
    [StringLength(50, ErrorMessage = "Назва не може перевищувати 50 символів")]
    public string Name { get; set; } = string.Empty;

    [StringLength(200, ErrorMessage = "Опис не може перевищувати 200 символів")]
    public string? Description { get; set; }
}
