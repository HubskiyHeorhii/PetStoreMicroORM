namespace PetStoreMicroORM.Models;

public class Category : IEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Description { get; set; }

    public override string ToString()
    {
        return $"ID: {Id} | Назва: {Name} | Опис: {Description}";
    }
}