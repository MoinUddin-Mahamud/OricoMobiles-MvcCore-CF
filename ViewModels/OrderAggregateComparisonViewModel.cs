using OricoMobiles_MvcCore_CF.Models;

namespace OricoMobiles_MvcCore_CF.ViewModels
{
    public class OrderAggregateComparisonViewModel
    {
        public OrderAggregateViewModel? LinqAggregates { get; set; }
        public List<StoredProcedureCustomerResultViewModel> StoredProcedureResults { get; set; } = new();
        public int SelectedCustomerId { get; set; }
        public CustomerAggregateViewModel? SelectedCustomerAggregate { get; set; }
        public List<Order>? CustomerOrders { get; set; }
    }

    public class StoredProcedureCustomerResultViewModel
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string? ContactNumber { get; set; }
        public string? ContactAddress { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalSpent { get; set; }
        public decimal AvgOrderValue { get; set; }
        public decimal MinOrderAmount { get; set; }
        public decimal MaxOrderAmount { get; set; }
        public DateTime? LastOrderDate { get; set; }
    }
}
