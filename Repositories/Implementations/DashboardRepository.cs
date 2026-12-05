using Dapper;
using PetStoreMicroORM.Data;
using PetStoreMicroORM.Models.ViewModels.Dashboard;
using PetStoreMicroORM.Repositories.Interfaces;

namespace PetStoreMicroORM.Repositories.Implementations;

public class DashboardRepository : IDashboardRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public DashboardRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<DashboardViewModel> GetDashboardAsync()
    {
        const string sql = @"
            SELECT
                (SELECT COUNT(*) FROM products)::int AS ""TotalProducts"",
                (SELECT COUNT(*) FROM categories)::int AS ""TotalCategories"",
                (SELECT COUNT(*) FROM customers)::int AS ""TotalCustomers"",
                (SELECT COUNT(*) FROM suppliers)::int AS ""TotalSuppliers"",
                (SELECT COUNT(*) FROM orders)::int AS ""TotalOrders"",

                (
                    SELECT COUNT(*)
                    FROM orders
                    WHERE LOWER(status) IN ('нове', 'новий', 'new', 'pending', 'очікує')
                )::int AS ""PendingOrders"",

                COALESCE(
                    (SELECT SUM(stock_quantity) FROM products), 0
                )::int AS ""TotalStockQuantity"",

                (
                    SELECT COUNT(*)
                    FROM products
                    WHERE stock_quantity <= 5
                )::int AS ""LowStockProducts"",

                COALESCE(
                    (SELECT SUM(price * stock_quantity) FROM products), 0
                ) AS ""InventoryValue"",

                COALESCE((
                    SELECT SUM(
                        order_totals.subtotal *
                        (1 - order_totals.discount_percent / 100.0)
                    )
                    FROM (
                        SELECT
                            o.id,
                            o.discount_percent,
                            COALESCE(SUM(oi.quantity * oi.unit_price), 0) AS subtotal
                        FROM orders o
                        LEFT JOIN order_items oi ON oi.order_id = o.id
                        WHERE LOWER(o.status) NOT IN
                            ('скасовано', 'скасований', 'cancelled', 'canceled')
                        GROUP BY o.id, o.discount_percent
                    ) AS order_totals
                ), 0) AS ""TotalRevenue"",

                COALESCE((
                    SELECT SUM(
                        order_totals.subtotal *
                        (1 - order_totals.discount_percent / 100.0)
                    )
                    FROM (
                        SELECT
                            o.id,
                            o.discount_percent,
                            COALESCE(SUM(oi.quantity * oi.unit_price), 0) AS subtotal
                        FROM orders o
                        LEFT JOIN order_items oi ON oi.order_id = o.id
                        WHERE o.order_date >= date_trunc('month', CURRENT_DATE)
                          AND LOWER(o.status) NOT IN
                            ('скасовано', 'скасований', 'cancelled', 'canceled')
                        GROUP BY o.id, o.discount_percent
                    ) AS order_totals
                ), 0) AS ""MonthlyRevenue"";

            SELECT
                o.id AS ""OrderId"",
                o.order_date AS ""OrderDate"",
                o.status AS ""Status"",
                c.full_name AS ""CustomerName"",
                COALESCE(SUM(oi.quantity * oi.unit_price), 0) *
                    (1 - o.discount_percent / 100.0) AS ""TotalAmount""
            FROM orders o
            INNER JOIN customers c ON c.id = o.customer_id
            LEFT JOIN order_items oi ON oi.order_id = o.id
            GROUP BY o.id, c.full_name
            ORDER BY o.order_date DESC
            LIMIT 5;

            SELECT
                p.id AS ""ProductId"",
                p.name AS ""ProductName"",
                COALESCE(SUM(oi.quantity), 0)::int AS ""QuantitySold"",
                COALESCE(SUM(
                    oi.quantity * oi.unit_price *
                    (1 - o.discount_percent / 100.0)
                ), 0) AS ""Revenue""
            FROM products p
            INNER JOIN order_items oi ON oi.product_id = p.id
            INNER JOIN orders o ON o.id = oi.order_id
            WHERE LOWER(o.status) NOT IN
                ('скасовано', 'скасований', 'cancelled', 'canceled')
            GROUP BY p.id, p.name
            ORDER BY ""QuantitySold"" DESC
            LIMIT 5;

            SELECT
                p.id AS ""ProductId"",
                p.name AS ""ProductName"",
                p.stock_quantity AS ""StockQuantity"",
                p.price AS ""Price"",
                c.name AS ""CategoryName""
            FROM products p
            INNER JOIN categories c ON c.id = p.category_id
            WHERE p.stock_quantity <= 5
            ORDER BY p.stock_quantity ASC, p.name
            LIMIT 10;
        ";

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        using var multi = await connection.QueryMultipleAsync(sql);

        var dashboard = await multi.ReadSingleAsync<DashboardViewModel>();

        dashboard.RecentOrders =
            (await multi.ReadAsync<RecentOrderViewModel>()).ToList();

        dashboard.TopProducts =
            (await multi.ReadAsync<TopProductViewModel>()).ToList();

        dashboard.LowStockItems =
            (await multi.ReadAsync<LowStockProductViewModel>()).ToList();

        return dashboard;
    }
}
