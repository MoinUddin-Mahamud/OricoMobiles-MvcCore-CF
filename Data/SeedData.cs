using OricoMobiles_MvcCore_CF.Models;
using Microsoft.AspNetCore.Identity;

namespace OricoMobiles_MvcCore_CF.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<AspNetRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<AspNetUser>>();

            if (!await roleManager.RoleExistsAsync("Admin"))
                await roleManager.CreateAsync(new AspNetRole { Name = "Admin" });

            const string adminEmail = "admin@oricomobiles.com";
            const string adminPassword = "Admin@123";

            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new AspNetUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(adminUser, adminPassword);
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(adminUser, "Admin");
            }
            else if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }

            var dbContext = serviceProvider.GetRequiredService<ApplicationDbContext>();

            if (!dbContext.ProductCategories.Any())
            {
                var smartphones = new ProductCategory { CategoryName = "Smartphones", CategoryDescription = "Latest mobile phones from top brands." };
                var accessories = new ProductCategory { CategoryName = "Accessories", CategoryDescription = "Cases, chargers, and headphones." };
                
                dbContext.ProductCategories.AddRange(smartphones, accessories);
                await dbContext.SaveChangesAsync();

                if (!dbContext.Products.Any())
                {
                    dbContext.Products.AddRange(
                        new Product { ProductName = "Orico Pro Max", Unit = "pcs", UnitPrice = 999.99m, AvailableQuantity = 50, ProductCategory = smartphones, IsActive = true },
                        new Product { ProductName = "Samsung Galaxy S24", Unit = "pcs", UnitPrice = 899.50m, AvailableQuantity = 30, ProductCategory = smartphones, IsActive = true },
                        new Product { ProductName = "Fast Charger 65W", Unit = "pcs", UnitPrice = 39.99m, AvailableQuantity = 100, ProductCategory = accessories, IsActive = true },
                        new Product { ProductName = "Wireless Earbuds", Unit = "pcs", UnitPrice = 129.00m, AvailableQuantity = 45, ProductCategory = accessories, IsActive = true }
                    );
                    await dbContext.SaveChangesAsync();
                }
            }
        }
    }
}
