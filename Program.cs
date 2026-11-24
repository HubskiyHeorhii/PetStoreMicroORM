using PetStoreMicroORM.Data;
using PetStoreMicroORM.Menus;

namespace PetStoreMicroORM;

public class Program
{
    public static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("================================");
        Console.WriteLine("   PET STORE MANAGEMENT SYSTEM");
        Console.WriteLine("================================");

        try
        {
            // Перевірка підключення до бази даних
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                Console.WriteLine("Підключення до PostgreSQL успішне!");
            }

            // Запуск головного меню
            MainMenu menu = new MainMenu();
            menu.Show();
        }
        catch (Exception ex)
        {
            Console.WriteLine("\nПомилка запуску програми!");
            Console.WriteLine(ex.Message);
        }
    }
}