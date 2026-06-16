using OricoMobiles_MvcCore_CF.Data;
using OricoMobiles_MvcCore_CF.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace OricoMobiles_MvcCore_CF.ViewComponents
{
    public class SalesStatisticsViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public SalesStatisticsViewComponent(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var stats = await _context.ProductCategories
                .Select(c => new SalesStatisticsItem
                {
                    CategoryName      = c.CategoryName ?? string.Empty,
                    TotalOrders       = c.OrderDetails.Select(od => od.OrderId).Distinct().Count(),
                    TotalQuantitySold = c.OrderDetails.Sum(od => od.OrderQuantity),
                    TotalRevenue      = c.OrderDetails.Sum(od => od.Amount),
                    AvgOrderValue     = c.OrderDetails.Any() ? c.OrderDetails.Average(od => od.Amount) : 0
                })
                .OrderByDescending(s => s.TotalRevenue)
                .ToListAsync();

            return View(stats);
        }
    }
}
