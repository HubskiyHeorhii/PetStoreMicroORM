using PetStoreMicroORM.Repositories;
using PetStoreMicroORM.Services;

namespace PetStoreMicroORM.Menus;

public class MainMenu
{
    private readonly CategoryRepository _categories = new();
    private readonly ProductRepository _products = new();
    private readonly SupplierRepository _suppliers = new();
    private readonly CustomerRepository _customers = new();
    private readonly OrderRepository _orders = new();
    private readonly OrderItemRepository _orderItems = new();
    private readonly DeliveryRepository _deliveries = new();

    private readonly ReportService _reports = new();

    public void Show()
    {
        while (true)
        {
            Console.WriteLine("\n================================");
            Console.WriteLine("       PET STORE MANAGEMENT");
            Console.WriteLine("================================");

            Console.WriteLine("1. Категорії");
            Console.WriteLine("2. Товари");
            Console.WriteLine("3. Постачальники");
            Console.WriteLine("4. Покупці");
            Console.WriteLine("5. Замовлення");
            Console.WriteLine("6. Позиції замовлень");
            Console.WriteLine("7. Поставки");
            Console.WriteLine("8. Звіти та аналітика");
            Console.WriteLine("0. Вихід");

            Console.Write("\nВаш вибір: ");

            string? choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        new TableMenu<Models.Category>(
                            _categories, "Категорії").Show();
                        break;

                    case "2":
                        new TableMenu<Models.Product>(
                            _products, "Товари").Show();
                        break;

                    case "3":
                        new TableMenu<Models.Supplier>(
                            _suppliers, "Постачальники").Show();
                        break;

                    case "4":
                        new TableMenu<Models.Customer>(
                            _customers, "Покупці").Show();
                        break;

                    case "5":
                        new TableMenu<Models.Order>(
                            _orders, "Замовлення").Show();
                        break;

                    case "6":
                        new TableMenu<Models.OrderItem>(
                            _orderItems, "Позиції замовлень").Show();
                        break;

                    case "7":
                        new TableMenu<Models.Delivery>(
                            _deliveries, "Поставки").Show();
                        break;

                    case "8":
                        ShowReports();
                        break;

                    case "0":
                        Console.WriteLine("Завершення роботи...");
                        return;

                    default:
                        Console.WriteLine("Невірний вибір!");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка роботи з базою: {ex.Message}");
            }
        }
    }

    private void ShowReports()
    {
        while (true)
        {
            Console.WriteLine("\n===== ЗВІТИ ТА АНАЛІТИКА =====");

            Console.WriteLine("1. Товари разом із категоріями (JOIN)");
            Console.WriteLine("2. Фільтрація товарів за ціною");
            Console.WriteLine("3. Кількість товарів (COUNT)");
            Console.WriteLine("4. Середня ціна товарів (AVG)");
            Console.WriteLine("5. Загальна вартість замовлень (SUM)");
            Console.WriteLine("6. Найдешевший товар (MIN)");
            Console.WriteLine("7. Найдорожчий товар (MAX)");
            Console.WriteLine("0. Назад");

            Console.Write("\nВаш вибір: ");

            string? choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        foreach (var item in _reports.GetProductsWithCategories())
                        {
                            Console.WriteLine(
                                $"ID: {item.Id} | {item.Name} | " +
                                $"Ціна: {item.Price} | " +
                                $"Категорія: {item.CategoryName}");
                        }
                        break;

                    case "2":
                        Console.Write("Мінімальна ціна: ");

                        if (decimal.TryParse(
                            Console.ReadLine(), out decimal price))
                        {
                            foreach (var item in
                                _reports.GetProductsByMinPrice(price))
                            {
                                Console.WriteLine(
                                    $"{item.Name} | {item.Price} | " +
                                    $"{item.CategoryName}");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Некоректна ціна!");
                        }
                        break;

                    case "3":
                        Console.WriteLine(
                            $"Кількість товарів: {_reports.GetProductsCount()}");
                        break;

                    case "4":
                        Console.WriteLine(
                            $"Середня ціна: {_reports.GetAverageProductPrice()}");
                        break;

                    case "5":
                        Console.WriteLine(
                            $"Загальна вартість: {_reports.GetTotalOrdersValue()}");
                        break;

                    case "6":
                        Console.WriteLine(
                            $"Мінімальна ціна: {_reports.GetMinProductPrice()}");
                        break;

                    case "7":
                        Console.WriteLine(
                            $"Максимальна ціна: {_reports.GetMaxProductPrice()}");
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Невірний вибір!");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }
        }
    }
}