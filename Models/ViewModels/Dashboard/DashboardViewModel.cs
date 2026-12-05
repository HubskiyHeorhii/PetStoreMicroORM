namespace PetStoreMicroORM.Models.ViewModels.Dashboard;

public class DashboardViewModel
{
    public int TotalProducts { get; set; }
    public int TotalCategories { get; set; }
    public int TotalCustomers { get; set; }
    public int TotalSuppliers { get; set; }

    public int TotalOrders { get; set; }
    public int PendingOrders { get; set; }

    public int TotalStockQuantity { get; set; }
    public int LowStockProducts { get; set; }

    public decimal InventoryValue { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal MonthlyRevenue { get; set; }

    public IEnumerable<RecentOrderViewModel> RecentOrders { get; set; } = [];
    public IEnumerable<TopProductViewModel> TopProducts { get; set; } = [];
    public IEnumerable<LowStockProductViewModel> LowStockItems { get; set; } = [];
}

public class RecentOrderViewModel
{
    public int OrderId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
}

public class TopProductViewModel
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int QuantitySold { get; set; }
    public decimal Revenue { get; set; }
}

public class LowStockProductViewModel
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int StockQuantity { get; set; }
    public decimal Price { get; set; }
    public string CategoryName { get; set; } = string.Empty;
}
