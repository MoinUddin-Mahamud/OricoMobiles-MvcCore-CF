using OricoMobiles_MvcCore_CF.Data;
using OricoMobiles_MvcCore_CF.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace OricoMobiles_MvcCore_CF.ViewComponents
{
    public class RecentOrdersViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public RecentOrdersViewComponent(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync(int count = 5)
        {
            var items = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderDetails)
                .OrderByDescending(o => o.OrderDate)
                .Take(count)
                .Select(o => new RecentOrderItem
                {
                    OrderId       = o.OrderId,
                    CustomerName  = o.Customer != null ? o.Customer.CustomerName ?? "Unknown" : "Unknown",
                    ContactNumber = o.Customer != null ? o.Customer.ContactNumber : "N/A",
                    OrderDate     = o.OrderDate,
                    TotalAmount   = o.TotalAmount,
                    ItemCount     = o.OrderDetails.Count()
                })
                .ToListAsync();

            return View(items);
        }
    }
}
