namespace PetStoreMicroORM.Models;

public class Customer : IEntity
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string? Phone { get; set; }
    public string? Email { get; set; }

    public override string ToString()
    {
        return $"ID: {Id} | ПІБ: {FullName} | " +
               $"Телефон: {Phone} | Email: {Email}";
    }
}