using OricoMobiles_MvcCore_CF.Data;
using OricoMobiles_MvcCore_CF.Models;
using OricoMobiles_MvcCore_CF.ViewModels;
using OricoMobiles_MvcCore_CF.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;

namespace OricoMobiles_MvcCore_CF.Controllers
{
    [Authorize]
    public class OrderController : BaseController
    {
        private readonly OrderAggregateService _aggregateService;
        private readonly ILogger<OrderController> _logger;

        public OrderController(
            ApplicationDbContext context,
            IMemoryCache cache,
            OrderAggregateService aggregateService,
            ILogger<OrderController> logger) : base(context, cache)
        {
            _aggregateService = aggregateService;
            _logger = logger;
        }

        // GET: Order
        public async Task<IActionResult> Index()
        {
            var orders = await _context.Orders
                .Include(o => o.Customer)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            var orderViewModels = orders.Select(o => new OrderMasterViewModel
            {
                OrderId = o.OrderId,
                CustomerName = o.Customer?.CustomerName ?? string.Empty,
                ContactNumber = o.Customer?.ContactNumber ?? string.Empty,
                ContactAddress = o.Customer?.ContactAddress ?? string.Empty,
                OrderDate = o.OrderDate,
                TotalAmount = o.TotalAmount,
                CustomerId = o.CustomerId
            }).ToList();

            return View(orderViewModels);
        }

        // GET: Order/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return BadRequest();

            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.ProductCategory)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null) return NotFound();

            var model = new OrderMasterViewModel
            {
                OrderId = order.OrderId,
                CustomerName = order.Customer?.CustomerName ?? string.Empty,
                ContactNumber = order.Customer?.ContactNumber ?? string.Empty,
                ContactAddress = order.Customer?.ContactAddress ?? string.Empty,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                OrderDetailsList = order.OrderDetails.Select(od => new OrderDetailsViewModel
                {
                    ProductName = od.Product?.ProductName,
                    CategoryName = od.ProductCategory?.CategoryName,
                    OrderQuantity = od.OrderQuantity,
                    OrderUnit = od.OrderUnit ?? string.Empty,
                    UnitPrice = od.UnitPrice,
                    Amount = od.Amount
                }).ToList()
            };

            return View(model);
        }

        // GET: Order/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.ProductCategories = new SelectList(await _context.ProductCategories.ToListAsync(), "ProductCategoryId", "CategoryName");
            return View(new OrderMasterViewModel());
        }

        // POST: Order/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(OrderMasterViewModel model, string? OrderDetailsListJson)
        {
            if (!string.IsNullOrEmpty(OrderDetailsListJson))
            {
                model.OrderDetailsList = JsonSerializer.Deserialize<List<OrderDetailsViewModel>>(OrderDetailsListJson)
                    ?? new List<OrderDetailsViewModel>();
            }

            if (ModelState.IsValid)
            {
                if (model.OrderDetailsList == null || !model.OrderDetailsList.Any())
                {
                    TempData["ErrorMessage"] = "Please add at least one product to the order.";
                    ViewBag.ProductCategories = new SelectList(await _context.ProductCategories.ToListAsync(), "ProductCategoryId", "CategoryName");
                    return View(model);
                }

                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    foreach (var item in model.OrderDetailsList)
                    {
                        var product = await _context.Products.FindAsync(item.ProductId);
                        if (product == null || product.AvailableQuantity < item.OrderQuantity)
                        {
                            TempData["ErrorMessage"] = $"Insufficient stock for {product?.ProductName ?? "product"}. Available: {product?.AvailableQuantity ?? 0}";
                            ViewBag.ProductCategories = new SelectList(await _context.ProductCategories.ToListAsync(), "ProductCategoryId", "CategoryName");
                            return View(model);
                        }
                    }

                    var customer = await _context.Customers
                        .FirstOrDefaultAsync(c => c.ContactNumber == model.ContactNumber);

                    if (customer == null)
                    {
                        customer = new Customer
                        {
                            CustomerName = model.CustomerName,
                            ContactNumber = model.ContactNumber,
                            ContactAddress = model.ContactAddress,
                            Email = model.Email,
                            Gender = model.Gender
                        };
                        _context.Customers.Add(customer);
                        await _context.SaveChangesAsync();
                    }

                    var order = new Order
                    {
                        CustomerId = customer.CustomerId,
                        OrderDate = DateTime.Now,
                        TotalAmount = model.OrderDetailsList.Sum(d => d.Amount)
                    };
                    _context.Orders.Add(order);
                    await _context.SaveChangesAsync();

                    foreach (var item in model.OrderDetailsList)
                    {
                        _context.OrderDetails.Add(new OrderDetail
                        {
                            OrderId = order.OrderId,
                            ProductCategoryId = item.ProductCategoryId,
                            ProductId = item.ProductId,
                            OrderQuantity = item.OrderQuantity,
                            OrderUnit = item.OrderUnit,
                            UnitPrice = item.UnitPrice,
                            Amount = item.Amount
                        });

                        var product = await _context.Products.FindAsync(item.ProductId);
                        if (product != null)
                        {
                            product.AvailableQuantity -= item.OrderQuantity;
                            _context.Entry(product).State = EntityState.Modified;
                        }
                    }

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    TempData["SuccessMessage"] = "Order placed successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    _logger.LogError(ex, "Error creating order");
                    TempData["ErrorMessage"] = "An error occurred while placing the order. Please try again.";
                    ViewBag.ProductCategories = new SelectList(await _context.ProductCategories.ToListAsync(), "ProductCategoryId", "CategoryName");
                    return View(model);
                }
            }

            ViewBag.ProductCategories = new SelectList(await _context.ProductCategories.ToListAsync(), "ProductCategoryId", "CategoryName");
            return View(model);
        }

        // GET: Order/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return BadRequest();

            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                        .ThenInclude(p => p!.ProductCategory)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.ProductCategory)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null) return NotFound();

            var model = new OrderMasterViewModel
            {
                OrderId = order.OrderId,
                CustomerName = order.Customer?.CustomerName ?? string.Empty,
                ContactNumber = order.Customer?.ContactNumber ?? string.Empty,
                ContactAddress = order.Customer?.ContactAddress ?? string.Empty,
                Email = order.Customer?.Email,
                Gender = order.Customer?.Gender,
                CustomerId = order.CustomerId,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                OrderDetailsList = order.OrderDetails.Select(od => new OrderDetailsViewModel
                {
                    OrderDetailId = od.OrderDetailId,
                    ProductCategoryId = od.ProductCategoryId,
                    CategoryName = od.ProductCategory?.CategoryName,
                    ProductId = od.ProductId,
                    ProductName = od.Product?.ProductName,
                    OrderQuantity = od.OrderQuantity,
                    OrderUnit = od.OrderUnit ?? string.Empty,
                    UnitPrice = od.UnitPrice,
                    Amount = od.Amount,
                    AvailableQuantity = (od.Product?.AvailableQuantity ?? 0) + od.OrderQuantity
                }).ToList()
            };

            ViewBag.ProductCategories = new SelectList(await _context.ProductCategories.ToListAsync(), "ProductCategoryId", "CategoryName");
            return View(model);
        }

        // POST: Order/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(OrderMasterViewModel model, string? OrderDetailsListJson)
        {
            if (!string.IsNullOrEmpty(OrderDetailsListJson))
            {
                model.OrderDetailsList = JsonSerializer.Deserialize<List<OrderDetailsViewModel>>(OrderDetailsListJson)
                    ?? new List<OrderDetailsViewModel>();
            }

            if (ModelState.IsValid)
            {
                if (model.OrderDetailsList == null || !model.OrderDetailsList.Any())
                {
                    TempData["ErrorMessage"] = "Please add at least one product to the order.";
                    ViewBag.ProductCategories = new SelectList(await _context.ProductCategories.ToListAsync(), "ProductCategoryId", "CategoryName");
                    return View(model);
                }

                using var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
                try
                {
                    var order = await _context.Orders
                        .Include(o => o.OrderDetails)
                        .FirstOrDefaultAsync(o => o.OrderId == model.OrderId);

                    if (order == null) return NotFound();

                    // Restore product quantities from old order details
                    foreach (var oldDetail in order.OrderDetails)
                    {
                        var product = await _context.Products.FindAsync(oldDetail.ProductId);
                        if (product != null) product.AvailableQuantity += oldDetail.OrderQuantity;
                    }

                    // Detach restored products so re-fetch below reads fresh DB values
                    foreach (var entry in _context.ChangeTracker.Entries<OricoMobiles_MvcCore_CF.Models.Product>().ToList())
                        entry.State = Microsoft.EntityFrameworkCore.EntityState.Detached;

                    // Validate new stock
                    foreach (var item in model.OrderDetailsList)
                    {
                        var product = await _context.Products.FindAsync(item.ProductId);
                        if (product == null || product.AvailableQuantity < item.OrderQuantity)
                        {
                            await transaction.RollbackAsync();
                            TempData["ErrorMessage"] = $"Insufficient stock for {product?.ProductName ?? "product"}. Available: {product?.AvailableQuantity ?? 0}";
                            ViewBag.ProductCategories = new SelectList(await _context.ProductCategories.ToListAsync(), "ProductCategoryId", "CategoryName");
                            return View(model);
                        }
                    }

                    // Customer management
                    var currentCustomer = await _context.Customers.FindAsync(model.CustomerId);
                    if (currentCustomer != null)
                    {
                        bool phoneChanged = currentCustomer.ContactNumber != model.ContactNumber;
                        bool nameChanged = currentCustomer.CustomerName != model.CustomerName;
                        bool addressChanged = currentCustomer.ContactAddress != model.ContactAddress;

                        if (phoneChanged && nameChanged)
                        {
                            currentCustomer.CustomerName = model.CustomerName;
                            currentCustomer.ContactNumber = model.ContactNumber;
                            currentCustomer.ContactAddress = model.ContactAddress;
                            _context.Entry(currentCustomer).State = EntityState.Modified;
                        }
                        else if (phoneChanged && !nameChanged)
                        {
                            var existingWithNewPhone = await _context.Customers
                                .FirstOrDefaultAsync(c => c.ContactNumber == model.ContactNumber);
                            if (existingWithNewPhone != null)
                                order.CustomerId = existingWithNewPhone.CustomerId;
                            else
                            {
                                var newCustomer = new Customer
                                {
                                    CustomerName = model.CustomerName,
                                    ContactNumber = model.ContactNumber,
                                    ContactAddress = model.ContactAddress
                                };
                                _context.Customers.Add(newCustomer);
                                await _context.SaveChangesAsync();
                                order.CustomerId = newCustomer.CustomerId;
                            }
                        }
                        else if (!phoneChanged && addressChanged)
                        {
                            currentCustomer.ContactAddress = model.ContactAddress;
                            _context.Entry(currentCustomer).State = EntityState.Modified;
                        }
                    }

                    // Remove old details and add new
                    _context.OrderDetails.RemoveRange(order.OrderDetails);
                    order.OrderDate = model.OrderDate;
                    order.TotalAmount = model.OrderDetailsList.Sum(d => d.Amount);

                    foreach (var item in model.OrderDetailsList)
                    {
                        _context.OrderDetails.Add(new OrderDetail
                        {
                            OrderId = order.OrderId,
                            ProductCategoryId = item.ProductCategoryId,
                            ProductId = item.ProductId,
                            OrderQuantity = item.OrderQuantity,
                            OrderUnit = item.OrderUnit,
                            UnitPrice = item.UnitPrice,
                            Amount = item.Amount
                        });

                        var product = await _context.Products.FindAsync(item.ProductId);
                        if (product != null)
                        {
                            product.AvailableQuantity -= item.OrderQuantity;
                            _context.Entry(product).State = EntityState.Modified;
                        }
                    }

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    TempData["SuccessMessage"] = "Order updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    _logger.LogError(ex, "Error updating order {Id}", model.OrderId);
                    TempData["ErrorMessage"] = "An error occurred while updating the order. Please try again.";
                    ViewBag.ProductCategories = new SelectList(await _context.ProductCategories.ToListAsync(), "ProductCategoryId", "CategoryName");
                    return View(model);
                }
            }

            ViewBag.ProductCategories = new SelectList(await _context.ProductCategories.ToListAsync(), "ProductCategoryId", "CategoryName");
            return View(model);
        }

        // GET: Order/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return BadRequest();

            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.ProductCategory)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null) return NotFound();

            var model = new OrderMasterViewModel
            {
                OrderId = order.OrderId,
                CustomerName = order.Customer?.CustomerName ?? string.Empty,
                ContactNumber = order.Customer?.ContactNumber ?? string.Empty,
                ContactAddress = order.Customer?.ContactAddress ?? string.Empty,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                OrderDetailsList = order.OrderDetails.Select(od => new OrderDetailsViewModel
                {
                    ProductName = od.Product?.ProductName,
                    CategoryName = od.ProductCategory?.CategoryName,
                    OrderQuantity = od.OrderQuantity,
                    OrderUnit = od.OrderUnit ?? string.Empty,
                    UnitPrice = od.UnitPrice,
                    Amount = od.Amount
                }).ToList()
            };

            return View(model);
        }

        // POST: Order/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var order = await _context.Orders
                    .Include(o => o.OrderDetails)
                    .FirstOrDefaultAsync(o => o.OrderId == id);

                if (order == null) return NotFound();

                foreach (var detail in order.OrderDetails)
                {
                    var product = await _context.Products.FindAsync(detail.ProductId);
                    if (product != null)
                    {
                        product.AvailableQuantity += detail.OrderQuantity;
                        _context.Entry(product).State = EntityState.Modified;
                    }
                }

                _context.OrderDetails.RemoveRange(order.OrderDetails);
                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                TempData["SuccessMessage"] = "Order deleted successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error deleting order {Id}", id);
                TempData["ErrorMessage"] = "An error occurred while deleting the order.";
                return RedirectToAction(nameof(Index));
            }
        }

        // AJAX: Get Product Details
        [HttpGet]
        public async Task<JsonResult> GetProductDetails(int productId)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null)
                return Json(new { success = false, message = "Product not available" });

            return Json(new
            {
                success = true,
                unit = product.Unit,
                unitPrice = product.UnitPrice,
                availableQuantity = product.AvailableQuantity
            });
        }

        // GET: Order/CustomerSummary
        public async Task<IActionResult> CustomerSummary()
        {
            var model = await _context.Customers
                .OrderBy(c => c.CustomerName)
                .Select(c => new CustomerOrderSummaryViewModel
                {
                    CustomerId = c.CustomerId,
                    CustomerName = c.CustomerName,
                    ContactNumber = c.ContactNumber,
                    ContactAddress = c.ContactAddress,
                    TotalOrders = _context.Orders.Count(o => o.CustomerId == c.CustomerId),
                    TotalSpent = _context.Orders
                        .Where(o => o.CustomerId == c.CustomerId)
                        .Sum(o => (decimal?)o.TotalAmount) ?? 0m,
                    LastOrderDate = _context.Orders
                        .Where(o => o.CustomerId == c.CustomerId)
                        .Max(o => (DateTime?)o.OrderDate)
                })
                .ToListAsync();

            return View(model);
        }

        // POST: Order/CustomerSummary
        [HttpPost]
        public IActionResult CustomerSummary(int CustomerId)
        {
            return RedirectToAction("CustomerOrderDetails", new { id = CustomerId });
        }

        // GET: Order/CustomerOrderDetails/5
        public async Task<IActionResult> CustomerOrderDetails(int id)
        {
            try
            {
                var customer = await _context.Customers
                    .Include(c => c.Orders)
                        .ThenInclude(o => o.OrderDetails)
                            .ThenInclude(od => od.Product)
                    .Include(c => c.Orders)
                        .ThenInclude(o => o.OrderDetails)
                            .ThenInclude(od => od.ProductCategory)
                    .FirstOrDefaultAsync(c => c.CustomerId == id);

                if (customer == null)
                {
                    TempData["ErrorMessage"] = "Customer not found.";
                    return RedirectToAction(nameof(CustomerSummary));
                }

                var viewModel = new CustomerOrderSummaryViewModel
                {
                    CustomerId = customer.CustomerId,
                    CustomerName = customer.CustomerName ?? string.Empty,
                    ContactNumber = customer.ContactNumber,
                    ContactAddress = customer.ContactAddress,
                    TotalOrders = customer.Orders?.Count ?? 0,
                    TotalSpent = customer.Orders?.Sum(o => o.TotalAmount) ?? 0,
                    LastOrderDate = customer.Orders?.OrderByDescending(o => o.OrderDate).FirstOrDefault()?.OrderDate,
                    Orders = customer.Orders?.Select(o => new OrderSummaryVM
                    {
                        OrderId = o.OrderId,
                        OrderDate = o.OrderDate,
                        TotalAmount = o.TotalAmount,
                        NumberOfItems = o.OrderDetails?.Count ?? 0
                    }).ToList() ?? new List<OrderSummaryVM>(),
                    OrderDetails = customer.Orders?
                        .SelectMany(o => o.OrderDetails ?? new List<OrderDetail>())
                        .Select(od => new OrderDetailSummaryVM
                        {
                            OrderId = od.OrderId ?? 0,
                            OrderDetailId = od.OrderDetailId,
                            ProductName = od.Product?.ProductName ?? string.Empty,
                            CategoryName = od.ProductCategory?.CategoryName ?? string.Empty,
                            OrderQuantity = od.OrderQuantity,
                            OrderUnit = od.OrderUnit,
                            UnitPrice = od.UnitPrice,
                            Amount = od.Amount,
                            CurrentStock = od.Product?.AvailableQuantity ?? 0
                        }).ToList() ?? new List<OrderDetailSummaryVM>()
                };

                ViewBag.CustomerDisplayName = $"{customer.CustomerName} ({customer.ContactNumber})";
                ViewBag.CustomerId = id;
                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading customer order details for customer {Id}", id);
                TempData["ErrorMessage"] = "An error occurred loading customer details.";
                return RedirectToAction(nameof(CustomerSummary));
            }
        }

        // GET: Order/MasterDetails — LINQ vs Stored Procedure comparison
        public async Task<IActionResult> MasterDetails(int? customerId)
        {
            var model = new OrderAggregateComparisonViewModel();
            model.LinqAggregates = await _aggregateService.GetOrderAggregatesAsync();

            var spResults = await _aggregateService.GetCustomerSummaryFromStoredProcedureAsync();
            foreach (var item in spResults)
            {
                try
                {
                    model.StoredProcedureResults.Add(new StoredProcedureCustomerResultViewModel
                    {
                        CustomerId = Convert.ToInt32(item["CustomerId"] ?? 0),
                        CustomerName = item["CustomerName"]?.ToString() ?? string.Empty,
                        ContactNumber = item["ContactNumber"]?.ToString(),
                        ContactAddress = item["ContactAddress"]?.ToString(),
                        TotalOrders = Convert.ToInt32(item["TotalOrders"] ?? 0),
                        TotalSpent = Convert.ToDecimal(item["TotalSpent"] ?? 0),
                        AvgOrderValue = Convert.ToDecimal(item["AvgOrderValue"] ?? 0),
                        MinOrderAmount = Convert.ToDecimal(item["MinOrderAmount"] ?? 0),
                        MaxOrderAmount = Convert.ToDecimal(item["MaxOrderAmount"] ?? 0),
                        LastOrderDate = item["LastOrderDate"] as DateTime?
                    });
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Error mapping SP result row");
                }
            }

            if (customerId.HasValue && customerId.Value > 0)
            {
                model.SelectedCustomerId = customerId.Value;
                model.SelectedCustomerAggregate = await _aggregateService.GetCustomerAggregateAsync(customerId.Value);

                var customer = await _context.Customers
                    .Include(c => c.Orders)
                        .ThenInclude(o => o.OrderDetails)
                    .FirstOrDefaultAsync(c => c.CustomerId == customerId.Value);

                if (customer != null)
                    model.CustomerOrders = customer.Orders.ToList();
            }

            return View(model);
        }

        // GET: Order/AggregateReport
        public async Task<IActionResult> AggregateReport()
        {
            var aggregates = await _aggregateService.GetOrderAggregatesAsync();
            return View(aggregates);
        }
    }
}
