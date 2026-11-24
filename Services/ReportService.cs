using Dapper;
using PetStoreMicroORM.Data;

namespace PetStoreMicroORM.Services;

public class ProductCategoryReport
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public string CategoryName { get; set; } = "";
}

public class ReportService
{
    // JOIN товарів та категорій
    public IEnumerable<ProductCategoryReport> GetProductsWithCategories()
    {
        using var connection = DatabaseConnection.GetConnection();

        string sql = @"
            SELECT
                p.id,
                p.name,
                p.price,
                c.name AS category_name
            FROM products p
            INNER JOIN categories c
                ON p.category_id = c.id
            ORDER BY p.id";

        return connection.Query<ProductCategoryReport>(sql).ToList();
    }

    // Фільтрація товарів за мінімальною ціною
    public IEnumerable<ProductCategoryReport> GetProductsByMinPrice(
        decimal minPrice)
    {
        using var connection = DatabaseConnection.GetConnection();

        string sql = @"
            SELECT
                p.id,
                p.name,
                p.price,
                c.name AS category_name
            FROM products p
            INNER JOIN categories c
                ON p.category_id = c.id
            WHERE p.price >= @MinPrice
            ORDER BY p.price";

        return connection.Query<ProductCategoryReport>(
            sql, new { MinPrice = minPrice }).ToList();
    }

    // COUNT - кількість товарів
    public int GetProductsCount()
    {
        using var connection = DatabaseConnection.GetConnection();

        string sql = "SELECT COUNT(*) FROM products";

        return connection.ExecuteScalar<int>(sql);
    }

    // AVG - середня ціна товарів
    public decimal GetAverageProductPrice()
    {
        using var connection = DatabaseConnection.GetConnection();

        string sql = @"
            SELECT COALESCE(AVG(price), 0)
            FROM products";

        return connection.ExecuteScalar<decimal>(sql);
    }

    // SUM - загальна вартість усіх позицій замовлень
    public decimal GetTotalOrdersValue()
    {
        using var connection = DatabaseConnection.GetConnection();

        string sql = @"
            SELECT COALESCE(SUM(quantity * unit_price), 0)
            FROM order_items";

        return connection.ExecuteScalar<decimal>(sql);
    }

    // MIN - мінімальна ціна
    public decimal GetMinProductPrice()
    {
        using var connection = DatabaseConnection.GetConnection();

        string sql = @"
            SELECT COALESCE(MIN(price), 0)
            FROM products";

        return connection.ExecuteScalar<decimal>(sql);
    }

    // MAX - максимальна ціна
    public decimal GetMaxProductPrice()
    {
        using var connection = DatabaseConnection.GetConnection();

        string sql = @"
            SELECT COALESCE(MAX(price), 0)
            FROM products";

        return connection.ExecuteScalar<decimal>(sql);
    }
}