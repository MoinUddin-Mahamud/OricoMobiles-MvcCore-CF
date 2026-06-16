namespace OricoMobiles_MvcCore_CF.ViewModels
{
    public class CustomerAggregateViewModel
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public int TotalOrders { get; set; }
        public decimal TotalSpent { get; set; }
        public decimal AvgOrderValue { get; set; }
        public decimal MinOrder { get; set; }
        public decimal MaxOrder { get; set; }
        public DateTime? LastOrderDate { get; set; }
    }
}
