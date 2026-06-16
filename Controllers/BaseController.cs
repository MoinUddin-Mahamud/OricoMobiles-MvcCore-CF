using OricoMobiles_MvcCore_CF.Data;
using OricoMobiles_MvcCore_CF.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Caching.Memory;
using System.Security.Claims;

namespace OricoMobiles_MvcCore_CF.Controllers;

public class BaseController : Controller
{
    protected readonly ApplicationDbContext _context;
    private readonly IMemoryCache _cache;

    public BaseController(ApplicationDbContext context, IMemoryCache cache)
    {
        _context = context;
        _cache = cache;
    }

    public override void OnActionExecuting(ActionExecutingContext filterContext)
    {
        base.OnActionExecuting(filterContext);

        if (User.Identity?.IsAuthenticated == true)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!string.IsNullOrEmpty(userId))
            {
                List<RolePermission> permissions;

                // Admin has all permissions - skip permission check
                if (User.IsInRole("Admin"))
                {
                    // Cache admin permissions too, but allow all
                    permissions = GetPermissionsFromCache(userId);
                    ViewBag.UserPermissions = permissions;
                    return;
                }

                permissions = GetPermissionsFromCache(userId);
                ViewBag.UserPermissions = permissions;

                // CHECK PERMISSION FOR CURRENT ACTION
                var controllerName = filterContext.RouteData.Values["controller"]?.ToString();
                var actionName = filterContext.RouteData.Values["action"]?.ToString();

                // Skip permission check for HomeController, RoleController, DashboardController
                if (controllerName == "Home" || controllerName == "Role" || controllerName == "Dashboard")
                {
                    return;
                }

                bool hasPermission = permissions.Any(p =>
                    p.ControllerName.Equals(controllerName, StringComparison.OrdinalIgnoreCase) &&
                    p.ActionName.Equals(actionName, StringComparison.OrdinalIgnoreCase));

                if (!hasPermission)
                {
                    TempData["ErrorMessage"] = $"Access Denied: You do not have permission to {actionName} {controllerName}.";
                    filterContext.Result = new ViewResult { ViewName = "Forbidden" };
                }
            }
        }
    }

   
    private List<RolePermission> GetPermissionsFromCache(string userId)
    {
        var cacheKey = $"perms_{userId}";
        if (!_cache.TryGetValue(cacheKey, out List<RolePermission>? permissions) || permissions == null)
        {
            var userRoles = _context.UserRoles
                .Where(ur => ur.UserId == userId)
                .Select(ur => ur.RoleId)
                .ToList();

            permissions = _context.RolePermissions
                .Where(p => userRoles.Contains(p.RoleId))
                .ToList();

            _cache.Set(cacheKey, permissions, TimeSpan.FromMinutes(5));
        }
        return permissions;
    }

    
    protected void InvalidatePermissionCache(string userId)
    {
        _cache.Remove($"perms_{userId}");
    }

    protected bool HasPermission(string controllerName, string actionName)
    {
        if (User.IsInRole("Admin")) return true;

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId)) return false;

        var permissions = GetPermissionsFromCache(userId);
        return permissions.Any(p =>
            p.ControllerName == controllerName &&
            p.ActionName == actionName);
    }
}
