namespace OricoMobiles_MvcCore_CF.ViewModels
{
    public class LowStockAlertItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string? ProductImage { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public int AvailableQuantity { get; set; }
        public string? Unit { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal StockValue { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    public class RecentOrderItem
    {
        public int OrderId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string? ContactNumber { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public int ItemCount { get; set; }
    }

    public class SalesStatisticsItem
    {
        public string CategoryName { get; set; } = string.Empty;
        public int TotalOrders { get; set; }
        public int TotalQuantitySold { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal AvgOrderValue { get; set; }
    }

    public class TopProductItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string? ProductImage { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public int TotalQuantitySold { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal UnitPrice { get; set; }
        public string? Unit { get; set; }
    }
}
