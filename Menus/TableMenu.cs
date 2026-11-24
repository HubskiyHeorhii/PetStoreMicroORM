using PetStoreMicroORM.Models;
using PetStoreMicroORM.Repositories;
using System.Globalization;
using System.Reflection;

namespace PetStoreMicroORM.Menus;

public class TableMenu<T> where T : class, IEntity, new()
{
    private readonly IRepository<T> _repository;
    private readonly string _title;

    public TableMenu(IRepository<T> repository, string title)
    {
        _repository = repository;
        _title = title;
    }

    public void Show()
    {
        while (true)
        {
            Console.WriteLine($"\n===== {_title} =====");
            Console.WriteLine("1. Показати всі записи");
            Console.WriteLine("2. Знайти запис за ID");
            Console.WriteLine("3. Додати запис");
            Console.WriteLine("4. Оновити запис");
            Console.WriteLine("5. Видалити запис");
            Console.WriteLine("0. Назад");

            Console.Write("Ваш вибір: ");
            string? choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        ShowAll();
                        break;

                    case "2":
                        ShowById();
                        break;

                    case "3":
                        Create();
                        break;

                    case "4":
                        Update();
                        break;

                    case "5":
                        Delete();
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

    private void ShowAll()
    {
        var items = _repository.GetAll();

        Console.WriteLine("\nСписок записів:");

        foreach (var item in items)
        {
            Console.WriteLine(item);
        }
    }

    private void ShowById()
    {
        int id = ReadInt("Введіть ID: ");

        var item = _repository.GetById(id);

        Console.WriteLine(item == null
            ? "Запис не знайдено."
            : item.ToString());
    }

    private void Create()
    {
        T entity = ReadEntity();

        int id = _repository.Create(entity);

        Console.WriteLine($"Запис успішно створено! ID: {id}");
    }

    private void Update()
    {
        int id = ReadInt("Введіть ID запису для оновлення: ");

        var entity = _repository.GetById(id);

        if (entity == null)
        {
            Console.WriteLine("Запис не знайдено.");
            return;
        }

        Console.WriteLine("Поточні дані:");
        Console.WriteLine(entity);

        Console.WriteLine("\nВведіть нові значення.");
        Console.WriteLine("Якщо поле не потрібно змінювати, залиште його порожнім.");

        entity = ReadEntity(entity);
        entity.Id = id;

        bool result = _repository.Update(entity);

        Console.WriteLine(result
            ? "Запис успішно оновлено!"
            : "Оновлення не виконано.");
    }

    private void Delete()
    {
        int id = ReadInt("Введіть ID для видалення: ");

        bool result = _repository.Delete(id);

        Console.WriteLine(result
            ? "Запис успішно видалено!"
            : "Запис не знайдено.");
    }

    private T ReadEntity(T? existing = null)
    {
        T entity = existing ?? new T();

        var properties = typeof(T).GetProperties()
            .Where(p => p.Name != "Id");

        foreach (PropertyInfo property in properties)
        {
            object? oldValue = property.GetValue(entity);

            Console.Write($"{property.Name}");

            if (existing != null)
            {
                Console.Write($" [{oldValue}]");
            }

            Console.Write(": ");

            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                if (existing != null)
                    continue;

                if (Nullable.GetUnderlyingType(property.PropertyType) != null)
                    property.SetValue(entity, null);

                continue;
            }

            Type targetType =
                Nullable.GetUnderlyingType(property.PropertyType)
                ?? property.PropertyType;

            object value;

            if (targetType == typeof(string))
            {
                value = input;
            }
            else if (targetType == typeof(DateTime))
            {
                value = DateTime.Parse(
                    input,
                    CultureInfo.CurrentCulture);
            }
            else
            {
                value = Convert.ChangeType(
                    input,
                    targetType,
                    CultureInfo.CurrentCulture);
            }

            property.SetValue(entity, value);
        }

        return entity;
    }

    private int ReadInt(string message)
    {
        while (true)
        {
            Console.Write(message);

            if (int.TryParse(Console.ReadLine(), out int value))
                return value;

            Console.WriteLine("Введіть коректне ціле число!");
        }
    }
}