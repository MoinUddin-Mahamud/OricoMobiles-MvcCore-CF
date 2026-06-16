using OricoMobiles_MvcCore_CF.Data;
using OricoMobiles_MvcCore_CF.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace OricoMobiles_MvcCore_CF.Services
{
    public class OrderAggregateService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<OrderAggregateService> _logger;

        public OrderAggregateService(ApplicationDbContext context, ILogger<OrderAggregateService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<OrderAggregateViewModel> GetOrderAggregatesAsync()
        {
            int totalOrders    = await _context.Orders.CountAsync();
            int totalItems     = await _context.OrderDetails.CountAsync();
            int totalCustomers = await _context.Customers.CountAsync();

            decimal totalRevenue    = totalOrders > 0 ? await _context.Orders.SumAsync(o => o.TotalAmount) : 0m;
            decimal totalItemsRev   = totalItems  > 0 ? await _context.OrderDetails.SumAsync(d => d.Amount) : 0m;
            decimal avgOrderValue   = totalOrders > 0 ? await _context.Orders.AverageAsync(o => o.TotalAmount) : 0m;
            decimal? minOrderAmount = totalOrders > 0 ? await _context.Orders.MinAsync(o => (decimal?)o.TotalAmount) : null;
            decimal? maxOrderAmount = totalOrders > 0 ? await _context.Orders.MaxAsync(o => (decimal?)o.TotalAmount) : null;
            decimal? minUnitPrice   = totalItems  > 0 ? await _context.OrderDetails.MinAsync(d => (decimal?)d.UnitPrice) : null;
            decimal? maxUnitPrice   = totalItems  > 0 ? await _context.OrderDetails.MaxAsync(d => (decimal?)d.UnitPrice) : null;
            DateTime? earliestDate  = totalOrders > 0 ? await _context.Orders.MinAsync(o => (DateTime?)o.OrderDate) : null;
            DateTime? latestDate    = totalOrders > 0 ? await _context.Orders.MaxAsync(o => (DateTime?)o.OrderDate) : null;

            var perCustomer = await _context.Customers
                .Select(c => new CustomerAggregateViewModel
                {
                    CustomerId    = c.CustomerId,
                    CustomerName  = c.CustomerName ?? string.Empty,
                    TotalOrders   = c.Orders.Count(),
                    TotalSpent    = c.Orders.Sum(o => o.TotalAmount),
                    AvgOrderValue = c.Orders.Count() > 0 ? c.Orders.Average(o => o.TotalAmount) : 0,
                    MinOrder      = c.Orders.Count() > 0 ? c.Orders.Min(o => o.TotalAmount) : 0,
                    MaxOrder      = c.Orders.Count() > 0 ? c.Orders.Max(o => o.TotalAmount) : 0,
                    LastOrderDate = c.Orders.OrderByDescending(o => o.OrderDate)
                                        .Select(o => (DateTime?)o.OrderDate).FirstOrDefault()
                })
                .OrderByDescending(c => c.TotalSpent)
                .ToListAsync();

            return new OrderAggregateViewModel
            {
                TotalOrders        = totalOrders,
                TotalOrderItems    = totalItems,
                TotalCustomers     = totalCustomers,
                TotalRevenue       = totalRevenue,
                TotalItemsRevenue  = totalItemsRev,
                AvgOrderValue      = Math.Round(avgOrderValue, 2),
                AvgItemsPerOrder   = totalOrders > 0 ? Math.Round((decimal)totalItems / totalOrders, 2) : 0,
                MinOrderAmount     = minOrderAmount ?? 0,
                MinUnitPrice       = minUnitPrice ?? 0,
                EarliestOrderDate  = earliestDate,
                MaxOrderAmount     = maxOrderAmount ?? 0,
                MaxUnitPrice       = maxUnitPrice ?? 0,
                LatestOrderDate    = latestDate,
                CustomerAggregates = perCustomer
            };
        }

        public async Task<CustomerAggregateViewModel?> GetCustomerAggregateAsync(int customerId)
        {
            return await _context.Customers
                .Where(c => c.CustomerId == customerId)
                .Select(c => new CustomerAggregateViewModel
                {
                    CustomerId    = c.CustomerId,
                    CustomerName  = c.CustomerName ?? string.Empty,
                    TotalOrders   = c.Orders.Count(),
                    TotalSpent    = c.Orders.Sum(o => o.TotalAmount),
                    AvgOrderValue = c.Orders.Count() > 0 ? c.Orders.Average(o => o.TotalAmount) : 0,
                    MinOrder      = c.Orders.Count() > 0 ? c.Orders.Min(o => o.TotalAmount) : 0,
                    MaxOrder      = c.Orders.Count() > 0 ? c.Orders.Max(o => o.TotalAmount) : 0,
                    LastOrderDate = c.Orders.OrderByDescending(o => o.OrderDate)
                                        .Select(o => (DateTime?)o.OrderDate).FirstOrDefault()
                })
                .FirstOrDefaultAsync();
        }

        public async Task<List<Dictionary<string, object?>>> GetCustomerSummaryFromStoredProcedureAsync()
        {
            var results = new List<Dictionary<string, object?>>();
            try
            {
                var connection = _context.Database.GetDbConnection();
                if (connection.State != ConnectionState.Open)
                    await connection.OpenAsync();

                using var command = connection.CreateCommand();
                command.CommandText    = "dbo.SP_GetCustomerOrderSummary";
                command.CommandType    = CommandType.StoredProcedure;
                command.CommandTimeout = 30;

                using var reader = await command.ExecuteReaderAsync();

                var columnCount = reader.FieldCount;
                var columnNames = new string[columnCount];
                for (int i = 0; i < columnCount; i++)
                    columnNames[i] = reader.GetName(i);

                while (await reader.ReadAsync())
                {
                    var row = new Dictionary<string, object?>(columnCount);
                    for (int i = 0; i < columnCount; i++)
                        row[columnNames[i]] = reader.IsDBNull(i) ? null : reader.GetValue(i);
                    results.Add(row);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error executing SP_GetCustomerOrderSummary");
            }
            return results;
        }
    }
}
