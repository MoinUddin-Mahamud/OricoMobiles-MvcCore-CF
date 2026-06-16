<div align="center">

# 📱 Orico Mobiles
### Enterprise Mobile Shop Management System

![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-8.0-512BD4?style=for-the-badge&logo=dotnet)
![Entity Framework](https://img.shields.io/badge/EF%20Core-8.0-512BD4?style=for-the-badge&logo=dotnet)
![SQL Server](https://img.shields.io/badge/SQL%20Server-2022-CC2927?style=for-the-badge&logo=microsoftsqlserver)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5.3-7952B3?style=for-the-badge&logo=bootstrap)
![License](https://img.shields.io/badge/License-MIT-green?style=for-the-badge)

*A production-ready, full-stack web application for end-to-end mobile retail management — built on ASP.NET Core 8 MVC with a Code First approach.*

</div>

---

## 📌 Overview

**Orico Mobiles** is a comprehensive shop management system designed for mobile retail businesses. It handles the complete operational lifecycle — from product cataloguing and inventory tracking to order processing, customer management, role-based access control, and business analytics — all within a clean, responsive web interface.

---

## 🏗️ Development Approach — Code First

This project follows the **Code First** approach using **Entity Framework Core 8**.

> All database schema is defined through C# model classes. EF Core Migrations generate and version the database automatically — no manual SQL scripts required for schema setup.

**How it works in this project:**

- Domain models (`Product`, `Order`, `Customer`, etc.) are defined in the `Models/` folder
- `ApplicationDbContext` maps them to database tables via EF Core conventions and Fluent API
- Migrations in the `Migrations/` folder capture every schema change as versioned C# code
- On first run, `Program.cs` applies all pending migrations and seeds initial data automatically
- The only raw SQL in the project is `SP_GetCustomerOrderSummary.sql` — a stored procedure registered through a dedicated migration for the analytics comparison view

---

## ✨ Key Features

| Module | Capabilities |
|---|---|
| **Product Management** | CRUD, image upload, stock tracking, active/inactive toggle, category filtering |
| **Order Management** | Master-detail orders, automatic stock deduction & restoration on edit/delete |
| **Customer Management** | Auto-created on first order, full order history, lifetime spending summary |
| **Dashboard** | Real-time ViewComponents — recent orders, top products, low-stock alerts, sales stats |
| **Analytics & Reports** | LINQ aggregates + Stored Procedure side-by-side comparison (`SP_GetCustomerOrderSummary`) |
| **Role & Permission System** | Granular per-controller/action permissions, instant cache invalidation on role change |
| **Identity & Auth** | Custom `AspNetUser` / `AspNetRole` via ASP.NET Core Identity — login, register, logout |
| **Seed Data** | Auto-seeds Admin user, 2 categories, and 4 sample products on first run |

---

## 🛠️ Tech Stack

| Layer | Technology | Purpose |
|---|---|---|
| Framework | ASP.NET Core 8 MVC | Web application framework |
| ORM | Entity Framework Core 8 — **Code First** | Database access & migrations |
| Database | SQL Server / LocalDB | Persistent data store |
| Authentication | ASP.NET Core Identity | User management & auth |
| Frontend | Bootstrap 5, Font Awesome 6 | Responsive UI |
| Caching | `IMemoryCache` | Permission caching per user |
| Architecture | MVC + ViewModels + ViewComponents | Separation of concerns |

---

## 🚀 Getting Started

### Prerequisites

| Requirement | Version | Link |
|---|---|---|
| .NET SDK | 8.0+ | [Download](https://dotnet.microsoft.com/download/dotnet/8) |
| SQL Server | Any (LocalDB included with VS) | [Download](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) |
| Visual Studio | 2022 v17+ | [Download](https://visualstudio.microsoft.com/) |
| EF Core Tools | 8.0+ | `dotnet tool install -g dotnet-ef` |

---

### ⚙️ Installation

**1. Clone the repository**
```bash
git clone https://github.com/<your-username>/MobileShop_MvcCore_CF.git
cd MobileShop_MvcCore_CF
```

**2. Configure the connection string**

Open `appsettings.json` and update `DefaultConnection`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=OricoMobiles_MvcCore_CF_DB;Trusted_Connection=True;MultipleActiveResultSets=true"
}
```

> Using SQL Server Express? Replace `(localdb)\\mssqllocaldb` with `.\\SQLEXPRESS`

**3. Apply migrations & seed the database**
```bash
dotnet ef database update
```
This creates the database, runs all migrations, registers the stored procedure, and seeds the initial data automatically.

**4. Trust the dev HTTPS certificate** *(first time only)*
```bash
dotnet dev-certs https --trust
```

**5. Run the application**
```bash
dotnet run
```

The app will be available at `https://localhost:7056` or `http://localhost:5056`

---

### 🔐 Default Admin Credentials

| Field | Value |
|---|---|
| Email | `admin@oricomobiles.com` |
| Password | `Admin@123` |

> ⚠️ **Security Notice:** Change this password immediately after first login in any production environment.

---

## 📁 Project Structure

```
OricoMobiles_MvcCore_CF/
│
├── Areas/
│   └── Identity/Pages/Account/     # Scaffolded Identity UI (Login, Register, Logout)
│
├── Controllers/
│   ├── BaseController.cs           # Permission enforcement — all controllers inherit this
│   ├── HomeController.cs
│   ├── ProductController.cs        # Owns GetProductsByCategory AJAX endpoint
│   ├── ProductCategoryController.cs
│   ├── OrderController.cs          # Stock deduction/restoration with SERIALIZABLE transactions
│   ├── DashboardController.cs
│   └── RoleController.cs           # Role & per-action permission management
│
├── Data/
│   ├── ApplicationDbContext.cs     # EF Core DbContext — Code First configuration
│   └── SeedData.cs                 # Auto-seeds admin, categories, and products
│
├── Database/
│   └── SP_GetCustomerOrderSummary.sql  # Stored procedure (registered via EF migration)
│
├── Helpers/
│   ├── PermissionHelper.cs         # Permission resolution logic
│   └── UnitHelper.cs               # Canonical unit list: pcs, pair, set, dozen…
│
├── Migrations/                     # EF Core Code First migration history
│
├── Models/                         # Domain entities — the source of truth for DB schema
│   ├── AspNetUser.cs / AspNetRole.cs
│   ├── Product.cs / ProductCategory.cs
│   ├── Order.cs / OrderDetail.cs
│   ├── Customer.cs
│   └── RolePermission.cs
│
├── Services/
│   ├── OrderAggregateService.cs    # LINQ & SP aggregate business logic
│   └── NoOpEmailSender.cs          # Identity email stub
│
├── ViewComponents/                 # Dashboard live widgets
│   ├── RecentOrdersViewComponent.cs
│   ├── TopProductsViewComponent.cs
│   ├── LowStockAlertsViewComponent.cs
│   └── SalesStatisticsViewComponent.cs
│
├── ViewModels/                     # DTOs — models are never passed directly to views
│
├── Views/                          # Razor views per controller
│
├── wwwroot/                        # Static assets (CSS, JS, Bootstrap, images)
│
├── appsettings.json                # Development configuration
├── appsettings.Production.json     # Production token placeholder (CI/CD ready)
└── Program.cs                      # App bootstrap, DI, middleware, migration runner
```

---

## 🌐 Production Deployment

```bash
# Publish a release build
dotnet publish -c Release -o ./publish
```

**Environment variable for production DB connection** (never commit real credentials):
```bash
ConnectionStrings__DefaultConnection="Server=YOUR_SERVER;Database=...;User Id=...;Password=..."
```

- `appsettings.Production.json` uses `#{PROD_CONNECTION_STRING}#` — compatible with Azure DevOps, GitHub Actions, and Octopus Deploy token replacement
- HTTPS redirection is enforced in `Program.cs` — ensure a valid SSL certificate is configured on your host
- For Azure: use **Key Vault** references; for AWS: use **Secrets Manager**

---

## 🗃️ Database

| Detail | Value |
|---|---|
| Approach | **Code First** (EF Core Migrations) |
| Default DB Name | `OricoMobiles_MvcCore_CF_DB` |
| Migration Count | 3 (InitialCreate, NewCreate, AddStoredProcedure) |
| Stored Procedures | `SP_GetCustomerOrderSummary` |
| Seed Data | 1 Admin user, 2 categories, 4 products |

**Useful commands:**
```bash
dotnet ef migrations add <MigrationName>   # Add a new migration after model changes
dotnet ef database update                  # Apply pending migrations
dotnet ef database drop                    # Drop and recreate from scratch
```

---

## 📄 License

This project is licensed under the **MIT License** — free to use, modify, and distribute.

---

<div align="center">

---

Crafted by

### Moin Uddin
*Full Stack .NET Developer*
---

*© 2026 Orico Mobiles. Built with ASP.NET Core 8 — Code First.*

</div>