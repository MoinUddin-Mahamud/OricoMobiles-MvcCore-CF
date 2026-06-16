using OricoMobiles_MvcCore_CF.Data;
using OricoMobiles_MvcCore_CF.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace OricoMobiles_MvcCore_CF.ViewComponents
{
    public class LowStockAlertsViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public LowStockAlertsViewComponent(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync(int threshold = 10, int count = 10)
        {
            var items = await _context.Products
                .Include(p => p.ProductCategory)
                .Where(p => p.IsActive && p.AvailableQuantity <= threshold)
                .OrderBy(p => p.AvailableQuantity)
                .Take(count)
                .Select(p => new LowStockAlertItem
                {
                    ProductId         = p.ProductId,
                    ProductName       = p.ProductName ?? string.Empty,
                    ProductImage      = p.ProductImage,
                    CategoryName      = p.ProductCategory != null ? p.ProductCategory.CategoryName ?? string.Empty : "Unknown",
                    AvailableQuantity = p.AvailableQuantity,
                    Unit              = p.Unit,
                    UnitPrice         = p.UnitPrice,
                    StockValue        = p.AvailableQuantity * p.UnitPrice,
                    Status            = p.AvailableQuantity == 0 ? "Out of Stock"
                                      : p.AvailableQuantity <= 5 ? "Critical"
                                      : "Low Stock"
                })
                .ToListAsync();

            ViewData["Threshold"] = threshold;
            return View(items);
        }
    }
}
