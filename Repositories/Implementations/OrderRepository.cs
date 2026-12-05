using Dapper;
using PetStoreMicroORM.Data;
using PetStoreMicroORM.Models.Entities;
using PetStoreMicroORM.Repositories.Interfaces;
using Npgsql;

namespace PetStoreMicroORM.Repositories.Implementations;

public class OrderRepository : IOrderRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public OrderRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<Order>> GetAllAsync()
    {
        const string sql = """
            SELECT
                o.id AS "Id",
                o.order_date AS "OrderDate",
                o.status AS "Status",
                o.customer_id AS "CustomerId",
                o.discount_percent AS "DiscountPercent",
                c.full_name AS "CustomerName"
            FROM orders o
            INNER JOIN customers c ON c.id = o.customer_id
            ORDER BY o.order_date DESC, o.id DESC;
            """;

        await using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryAsync<Order>(sql);
    }

    public async Task<Order?> GetByIdAsync(int id)
    {
        const string sql = """
            SELECT
                o.id AS "Id",
                o.order_date AS "OrderDate",
                o.status AS "Status",
                o.customer_id AS "CustomerId",
                o.discount_percent AS "DiscountPercent",
                c.full_name AS "CustomerName"
            FROM orders o
            INNER JOIN customers c ON c.id = o.customer_id
            WHERE o.id = @Id;
            """;

        await using var connection = _connectionFactory.CreateConnection();

        return await connection.QuerySingleOrDefaultAsync<Order>(
            sql,
            new { Id = id });
    }

    public async Task<int> CreateWithItemsAsync(
        Order order,
        IReadOnlyCollection<OrderItem> items)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            const string insertOrderSql = """
                INSERT INTO orders
                    (order_date, status, customer_id, discount_percent)
                VALUES
                    (@OrderDate, @Status, @CustomerId, @DiscountPercent)
                RETURNING id;
                """;

            var orderId = await connection.ExecuteScalarAsync<int>(
                insertOrderSql,
                order,
                transaction);

            foreach (var item in items)
            {
                await AddItemAndDecreaseStockAsync(
                    connection,
                    transaction,
                    orderId,
                    item);
            }

            await transaction.CommitAsync();
            return orderId;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<bool> UpdateWithItemsAsync(
        Order order,
        IReadOnlyCollection<OrderItem> items)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            // Блокуємо рядок замовлення, щоб паралельний запит
            // не міг скасувати його під час редагування.
            const string lockOrderSql = """
                SELECT status
                FROM orders
                WHERE id = @Id
                FOR UPDATE;
                """;

            var currentStatus = await connection.QuerySingleOrDefaultAsync<string>(
                lockOrderSql,
                new { order.Id },
                transaction);

            if (currentStatus == null ||
                currentStatus == "Completed" ||
                currentStatus == "Cancelled")
            {
                await transaction.RollbackAsync();
                return false;
            }

            // Не дозволяємо змінити статус через редагування.
            order.Status = currentStatus;

            const string oldItemsSql = """
                SELECT
                    product_id AS "ProductId",
                    SUM(quantity)::integer AS "Quantity"
                FROM order_items
                WHERE order_id = @OrderId
                GROUP BY product_id;
                """;

            var oldItems = (await connection.QueryAsync<OrderItem>(
                oldItemsSql,
                new { OrderId = order.Id },
                transaction)).ToList();

            // Повертаємо старі товари на склад.
            foreach (var oldItem in oldItems)
            {
                const string restoreStockSql = """
                    UPDATE products
                    SET stock_quantity = stock_quantity + @Quantity
                    WHERE id = @ProductId;
                    """;

                var affected = await connection.ExecuteAsync(
                    restoreStockSql,
                    oldItem,
                    transaction);

                if (affected == 0)
                    throw new InvalidOperationException(
                        $"Не знайдено товар ID {oldItem.ProductId}.");
            }

            const string updateOrderSql = """
                UPDATE orders
                SET order_date = @OrderDate,
                    customer_id = @CustomerId,
                    discount_percent = @DiscountPercent
                WHERE id = @Id;
                """;

            var updated = await connection.ExecuteAsync(
                updateOrderSql,
                order,
                transaction);

            if (updated == 0)
            {
                await transaction.RollbackAsync();
                return false;
            }

            const string deleteOldItemsSql = """
                DELETE FROM order_items
                WHERE order_id = @OrderId;
                """;

            await connection.ExecuteAsync(
                deleteOldItemsSql,
                new { OrderId = order.Id },
                transaction);

            foreach (var item in items)
            {
                await AddItemAndDecreaseStockAsync(
                    connection,
                    transaction,
                    order.Id,
                    item);
            }

            await transaction.CommitAsync();
            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
    public async Task<bool> DeleteWithItemsAsync(int id)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            const string lockOrderSql = """
                SELECT status
                FROM orders
                WHERE id = @Id
                FOR UPDATE;
                """;

            var status = await connection.QuerySingleOrDefaultAsync<string>(
                lockOrderSql,
                new { Id = id },
                transaction);

            if (status == null)
            {
                await transaction.RollbackAsync();
                return false;
            }

            // Товари повертаються тільки для активних замовлень.
            // Completed — уже продані, Cancelled — уже повернуті.
            if (status == "New" || status == "Processing")
            {
                const string oldItemsSql = """
                    SELECT
                        product_id AS "ProductId",
                        SUM(quantity)::integer AS "Quantity"
                    FROM order_items
                    WHERE order_id = @OrderId
                    GROUP BY product_id;
                    """;

                var oldItems = await connection.QueryAsync<OrderItem>(
                    oldItemsSql,
                    new { OrderId = id },
                    transaction);

                foreach (var item in oldItems)
                {
                    const string restoreStockSql = """
                        UPDATE products
                        SET stock_quantity = stock_quantity + @Quantity
                        WHERE id = @ProductId;
                        """;

                    await connection.ExecuteAsync(
                        restoreStockSql,
                        item,
                        transaction);
                }
            }

            const string deleteItemsSql = """
                DELETE FROM order_items
                WHERE order_id = @OrderId;
                """;

            await connection.ExecuteAsync(
                deleteItemsSql,
                new { OrderId = id },
                transaction);

            const string deleteOrderSql = """
                DELETE FROM orders
                WHERE id = @Id;
                """;

            var deleted = await connection.ExecuteAsync(
                deleteOrderSql,
                new { Id = id },
                transaction);

            if (deleted == 0)
            {
                await transaction.RollbackAsync();
                return false;
            }

            await transaction.CommitAsync();
            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
    private static async Task AddItemAndDecreaseStockAsync(
        NpgsqlConnection connection,
        NpgsqlTransaction transaction,
        int orderId,
        OrderItem item)
    {
        // Ціну отримуємо з БД, одночасно перевіряючи залишок
        // та списуючи потрібну кількість.
        const string decreaseStockSql = """
            UPDATE products
            SET stock_quantity = stock_quantity - @Quantity
            WHERE id = @ProductId
              AND stock_quantity >= @Quantity
            RETURNING price;
            """;

        var databasePrice = await connection.QuerySingleOrDefaultAsync<decimal?>(
            decreaseStockSql,
            new
            {
                item.ProductId,
                item.Quantity
            },
            transaction);

        if (databasePrice == null)
{
    const string getProductNameSql = """
        SELECT name
        FROM products
        WHERE id = @ProductId;
        """;

    var productName = await connection.QuerySingleOrDefaultAsync<string>(
        getProductNameSql,
        new { item.ProductId },
        transaction);

    if (productName == null)
    {
        throw new InvalidOperationException(
            "Один із товарів у замовленні більше не доступний.");
    }

    throw new InvalidOperationException(
        $"Недостатньо товару «{productName}» на складі. Перевірте доступну кількість.");
}

        const string insertItemSql = """
            INSERT INTO order_items
                (order_id, product_id, quantity, unit_price)
            VALUES
                (@OrderId, @ProductId, @Quantity, @UnitPrice);
            """;

        await connection.ExecuteAsync(
            insertItemSql,
            new
            {
                OrderId = orderId,
                item.ProductId,
                item.Quantity,
                UnitPrice = databasePrice.Value
            },
            transaction);
    }
    public async Task<bool> UpdateStatusAsync(int id, string status)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            const string getStatusSql = """
                SELECT status
                FROM orders
                WHERE id = @Id
                FOR UPDATE;
                """;

            var currentStatus = await connection.QuerySingleOrDefaultAsync<string>(
                getStatusSql,
                new { Id = id },
                transaction);

            if (currentStatus == null)
            {
                await transaction.RollbackAsync();
                return false;
            }

            var allowedTransitions = new Dictionary<string, string[]>
            {
                ["New"] = ["Processing", "Cancelled"],
                ["Processing"] = ["Completed", "Cancelled"]
            };

            if (!allowedTransitions.TryGetValue(
                currentStatus, out var allowedStatuses) ||
                !allowedStatuses.Contains(status))
            {
                await transaction.RollbackAsync();
                return false;
            }

            if (status == "Cancelled")
            {
                const string restoreStockSql = """
                    UPDATE products p
                    SET stock_quantity = p.stock_quantity + items.total_quantity
                    FROM (
                        SELECT product_id, SUM(quantity)::INTEGER AS total_quantity
                        FROM order_items
                        WHERE order_id = @Id
                        GROUP BY product_id
                    ) items
                    WHERE p.id = items.product_id;
                    """;

                await connection.ExecuteAsync(
                    restoreStockSql,
                    new { Id = id },
                    transaction);
            }

            const string updateStatusSql = """
                UPDATE orders
                SET status = @Status
                WHERE id = @Id;
                """;

            await connection.ExecuteAsync(
                updateStatusSql,
                new { Id = id, Status = status },
                transaction);

            await transaction.CommitAsync();
            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}