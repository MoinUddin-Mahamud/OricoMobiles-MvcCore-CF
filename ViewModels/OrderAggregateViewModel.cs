namespace OricoMobiles_MvcCore_CF.ViewModels
{
    public class OrderAggregateViewModel
    {
        public int TotalOrders { get; set; }
        public int TotalOrderItems { get; set; }
        public int TotalCustomers { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal TotalItemsRevenue { get; set; }
        public decimal AvgOrderValue { get; set; }
        public decimal AvgItemsPerOrder { get; set; }
        public decimal MinOrderAmount { get; set; }
        public decimal MinUnitPrice { get; set; }
        public DateTime? EarliestOrderDate { get; set; }
        public decimal MaxOrderAmount { get; set; }
        public decimal MaxUnitPrice { get; set; }
        public DateTime? LatestOrderDate { get; set; }
        public List<CustomerAggregateViewModel> CustomerAggregates { get; set; } = new();
    }
}
