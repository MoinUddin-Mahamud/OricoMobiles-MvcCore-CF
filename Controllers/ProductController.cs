using OricoMobiles_MvcCore_CF.Data;
using OricoMobiles_MvcCore_CF.Helpers;
using OricoMobiles_MvcCore_CF.Models;
using OricoMobiles_MvcCore_CF.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace OricoMobiles_MvcCore_CF.Controllers
{
    [Authorize]
    public class ProductController : BaseController
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ILogger<ProductController> _logger;

        private const string ImageFolder = "images";

        public ProductController(
            ApplicationDbContext context,
            IMemoryCache cache,
            IWebHostEnvironment webHostEnvironment,
            ILogger<ProductController> logger) : base(context, cache)
        {
            _webHostEnvironment = webHostEnvironment;
            _logger = logger;
        }

        // GET: Product
        public async Task<IActionResult> Index(int? categoryId, string? searchName, bool? isActive)
        {
            var products = _context.Products.Include(p => p.ProductCategory).AsQueryable();

            if (categoryId.HasValue && categoryId.Value > 0)
                products = products.Where(p => p.ProductCategoryId == categoryId.Value);

            if (!string.IsNullOrEmpty(searchName))
                products = products.Where(p => p.ProductName.Contains(searchName));

            if (isActive.HasValue)
                products = products.Where(p => p.IsActive == isActive.Value);

            var productList = await products.ToListAsync();

            var productViewModels = productList.Select(p => new ProductViewModel
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName ?? string.Empty,
                Unit = p.Unit ?? string.Empty,
                UnitPrice = p.UnitPrice,
                AvailableQuantity = p.AvailableQuantity,
                ProductImage = p.ProductImage,
                IsActive = p.IsActive,
                ProductCategoryId = p.ProductCategoryId,
                CategoryName = p.ProductCategory?.CategoryName ?? string.Empty,
            }).ToList();

            ViewBag.Categories = new SelectList(await _context.ProductCategories.ToListAsync(), "ProductCategoryId", "CategoryName");
            ViewBag.SelectedCategory = categoryId;
            ViewBag.SearchName = searchName;
            ViewBag.IsActive = isActive;

            return View(productViewModels);
        }

        // GET: Product/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return BadRequest();

            var product = await _context.Products
                .Include(p => p.ProductCategory)
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null) return NotFound();

            var model = new ProductViewModel
            {
                ProductId         = product.ProductId,
                ProductName       = product.ProductName ?? string.Empty,
                Unit              = product.Unit ?? string.Empty,
                UnitPrice         = product.UnitPrice,
                AvailableQuantity = product.AvailableQuantity,
                IsActive          = product.IsActive,
                ProductImage      = product.ProductImage,
                ProductCategoryId = product.ProductCategoryId,
                CategoryName      = product.ProductCategory?.CategoryName ?? string.Empty
            };
            return View(model);
        }

        // GET: Product/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.ProductCategoryId = new SelectList(await _context.ProductCategories.ToListAsync(), "ProductCategoryId", "CategoryName");
            ViewBag.Units = new SelectList(UnitHelper.GetUnits());
            return View();
        }

        // POST: Product/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductViewModel model)
        {
            if (ModelState.IsValid)
            {
                var product = new Product
                {
                    ProductName = model.ProductName,
                    Unit = model.Unit,
                    UnitPrice = model.UnitPrice,
                    AvailableQuantity = model.AvailableQuantity,
                    IsActive = model.IsActive,
                    ProductCategoryId = model.ProductCategoryId.Value
                };

                if (model.ImageFile != null && model.ImageFile.Length > 0)
                {
                    var imageResult = await SaveImageAsync(model.ImageFile);
                    if (imageResult.IsError)
                    {
                        ModelState.AddModelError("ImageFile", imageResult.ErrorMessage!);
                        await RepopulateDropdowns(model);
                        return View(model);
                    }
                    product.ProductImage = imageResult.FileName;
                }

                _context.Products.Add(product);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Product created successfully!";
                return RedirectToAction(nameof(Index));
            }

            await RepopulateDropdowns(model);
            return View(model);
        }

        // GET: Product/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return BadRequest();

            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            var model = new ProductViewModel
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                Unit = product.Unit ?? string.Empty,
                UnitPrice = product.UnitPrice,
                AvailableQuantity = product.AvailableQuantity,
                IsActive = product.IsActive,
                ProductImage = product.ProductImage,
                ProductCategoryId = product.ProductCategoryId,
            };

            await RepopulateDropdowns(model);
            return View(model);
        }

        // POST: Product/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ProductViewModel model)
        {
            if (ModelState.IsValid)
            {
                var product = await _context.Products.FindAsync(model.ProductId);
                if (product == null) return NotFound();

                product.ProductName = model.ProductName;
                product.Unit = model.Unit;
                product.UnitPrice = model.UnitPrice;
                product.AvailableQuantity = model.AvailableQuantity;
                product.IsActive = model.IsActive;
                product.ProductCategoryId = model.ProductCategoryId.Value;

                if (model.ImageFile != null && model.ImageFile.Length > 0)
                {
                    var imageResult = await SaveImageAsync(model.ImageFile);
                    if (imageResult.IsError)
                    {
                        ModelState.AddModelError("ImageFile", imageResult.ErrorMessage!);
                        await RepopulateDropdowns(model);
                        return View(model);
                    }

                    // Delete old image
                    DeleteImage(product.ProductImage);
                    product.ProductImage = imageResult.FileName;
                }

                _context.Entry(product).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Product updated successfully!";
                return RedirectToAction(nameof(Index));
            }

            await RepopulateDropdowns(model);
            return View(model);
        }

        // GET: Product/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return BadRequest();

            var product = await _context.Products
                .Include(p => p.ProductCategory)
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null) return NotFound();

            var model = new ProductViewModel
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                Unit = product.Unit ?? string.Empty,
                UnitPrice = product.UnitPrice,
                AvailableQuantity = product.AvailableQuantity,
                IsActive = product.IsActive,
                ProductImage = product.ProductImage,
                ProductCategoryId = product.ProductCategoryId,
                CategoryName = product.ProductCategory?.CategoryName
            };

            return View(model);
        }

        // POST: Product/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var product = await _context.Products.FindAsync(id);
                if (product == null) return NotFound();

                DeleteImage(product.ProductImage);

                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Product deleted successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting product {Id}", id);
                TempData["ErrorMessage"] = "Cannot delete this product. It may have related orders.";
                return RedirectToAction(nameof(Index));
            }
        }

        // AJAX: Get Products by Category (single authoritative endpoint)
        [HttpGet]
        public async Task<JsonResult> GetProductsByCategory(int categoryId)
        {
            var products = await _context.Products
                .Where(p => p.ProductCategoryId == categoryId && p.IsActive)
                .Select(p => new
                {
                    ProductId = p.ProductId,
                    ProductName = p.ProductName,
                    Unit = p.Unit,
                    UnitPrice = p.UnitPrice,
                    AvailableQuantity = p.AvailableQuantity
                })
                .OrderBy(p => p.ProductName)
                .ToListAsync();

            return Json(products);
        }

        // ── Private Helpers ────────────────────────────────────────────────

        private async Task RepopulateDropdowns(ProductViewModel model)
        {
            ViewBag.ProductCategoryId = new SelectList(
                await _context.ProductCategories.ToListAsync(),
                "ProductCategoryId", "CategoryName", model.ProductCategoryId);
            ViewBag.Units = new SelectList(UnitHelper.GetUnits(), model.Unit);
        }

        private async Task<(bool IsError, string? ErrorMessage, string? FileName)> SaveImageAsync(IFormFile file)
        {
            var allowedTypes = new[] { "image/jpeg", "image/png", "image/gif", "image/webp" };
            if (!allowedTypes.Contains(file.ContentType.ToLower()))
                return (true, "Only image files (jpg, png, gif, webp) are allowed.", null);

            if (file.Length > 5 * 1024 * 1024)
                return (true, "Image file size must be under 5 MB.", null);

            var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, ImageFolder);
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName).ToLower();
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
                await file.CopyToAsync(stream);

            return (false, null, fileName);
        }

        private void DeleteImage(string? imageName)
        {
            if (string.IsNullOrEmpty(imageName)) return;
            var imagePath = Path.Combine(_webHostEnvironment.WebRootPath, ImageFolder, imageName);
            if (System.IO.File.Exists(imagePath))
                System.IO.File.Delete(imagePath);
        }
    }
}
