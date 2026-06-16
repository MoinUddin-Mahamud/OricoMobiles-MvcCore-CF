using OricoMobiles_MvcCore_CF.Data;
using OricoMobiles_MvcCore_CF.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace OricoMobiles_MvcCore_CF.ViewComponents
{
    public class TopProductsViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public TopProductsViewComponent(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync(int count = 5)
        {
            var items = await _context.Products
                .Include(p => p.ProductCategory)
                .Include(p => p.OrderDetails)
                .Where(p => p.OrderDetails.Any())
                .Select(p => new TopProductItem
                {
                    ProductId         = p.ProductId,
                    ProductName       = p.ProductName ?? string.Empty,
                    ProductImage      = p.ProductImage,
                    CategoryName      = p.ProductCategory != null ? p.ProductCategory.CategoryName ?? string.Empty : "Unknown",
                    TotalQuantitySold = p.OrderDetails.Sum(od => od.OrderQuantity),
                    TotalRevenue      = p.OrderDetails.Sum(od => od.Amount),
                    UnitPrice         = p.UnitPrice,
                    Unit              = p.Unit
                })
                .OrderByDescending(p => p.TotalQuantitySold)
                .Take(count)
                .ToListAsync();

            return View(items);
        }
    }
}
