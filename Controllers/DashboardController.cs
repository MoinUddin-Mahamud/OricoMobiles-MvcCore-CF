using OricoMobiles_MvcCore_CF.Data;
using OricoMobiles_MvcCore_CF.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace OricoMobiles_MvcCore_CF.Controllers
{
    [Authorize]
    public class DashboardController : BaseController
    {
        private readonly OrderAggregateService _aggregateService;

        public DashboardController(ApplicationDbContext context, IMemoryCache cache, OrderAggregateService aggregateService)
            : base(context, cache)
        {
            _aggregateService = aggregateService;
        }

        // GET: Dashboard
        public async Task<IActionResult> Index()
        {
            var aggregates = await _aggregateService.GetOrderAggregatesAsync();
            return View(aggregates);
        }

        // GET: Dashboard/CustomerAggregates
        public async Task<IActionResult> CustomerAggregates()
        {
            var aggregates = await _aggregateService.GetOrderAggregatesAsync();
            return View(aggregates.CustomerAggregates);
        }

        // GET: Dashboard/CustomerDetail/5
        public async Task<IActionResult> CustomerDetail(int id)
        {
            var customerAggregate = await _aggregateService.GetCustomerAggregateAsync(id);
            if (customerAggregate == null)
                return NotFound();
            return View(customerAggregate);
        }
    }
}
