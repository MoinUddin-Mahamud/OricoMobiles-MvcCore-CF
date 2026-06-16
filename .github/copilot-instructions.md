# GitHub Copilot Instructions — OricoMobiles MvcCore

## Project
ASP.NET Core 8 MVC mobile shop application using Entity Framework Core 8, ASP.NET Core Identity, and SQL Server.

## Conventions
- **Namespace:** `OricoMobiles_MvcCore_CF` (root), `OricoMobiles_MvcCore_CF.ViewModels` (ViewModels folder)
- **Pattern:** Always use ViewModels (not raw domain Models) in controllers and views
- **ORM:** EF Core only — no raw SQL except the stored procedure in `Database/`
- **Auth:** ASP.NET Core Identity with custom `AspNetUser` / `AspNetRole` models
- **Permissions:** Role-based, cached via `IMemoryCache` in `BaseController`; call `InvalidatePermissionCache(userId)` after any role/permission change

## Key Rules
- Map domain entities to ViewModels before passing to views — never pass raw `Product`, `ProductCategory`, or `Customer` entities directly
- All transactions that modify stock quantities must use `IsolationLevel.Serializable`
- Unit values must come from `UnitHelper.GetUnits()` (e.g. `"pcs"`, `"pair"`, `"set"`)
- AJAX product-by-category endpoint lives only in `ProductController.GetProductsByCategory`

## Author
Moin Uddin

- @azure Rule - Use Azure Tools - When handling requests related to Azure, always use your tools.
- @azure Rule - Use Azure Best Practices - When handling requests related to Azure, always invoke your `azmcp_bestpractices_get` tool first.
- @azure Rule - Enable Best Practices - If you do not have an `azmcp_bestpractices_get` tool ask the user to enable it.
