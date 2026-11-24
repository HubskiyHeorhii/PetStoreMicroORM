namespace PetStoreMicroORM.Models;

public class Supplier : IEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }

    public override string ToString()
    {
        return $"ID: {Id} | Назва: {Name} | Телефон: {Phone} | " +
               $"Email: {Email} | Адреса: {Address}";
    }
}