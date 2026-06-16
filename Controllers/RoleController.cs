using OricoMobiles_MvcCore_CF.Data;
using OricoMobiles_MvcCore_CF.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System.Reflection;

namespace OricoMobiles_MvcCore_CF.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RoleController : BaseController
    {
        private readonly UserManager<AspNetUser> _userManager;
        private readonly RoleManager<AspNetRole> _roleManager;

        public RoleController(
            ApplicationDbContext context,
            IMemoryCache cache,
            UserManager<AspNetUser> userManager,
            RoleManager<AspNetRole> roleManager) : base(context, cache)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<IActionResult> Index()
        {
            var rolelist = await _context.Roles
                .OrderBy(r => r.Name)
                .Select(r => new SelectListItem { Value = r.Id, Text = r.Name })
                .ToListAsync();

            var userlist = await _context.Users
                .OrderBy(u => u.UserName)
                .Select(u => new SelectListItem { Value = u.UserName, Text = u.UserName })
                .ToListAsync();

            ViewBag.Roles = rolelist;
            ViewBag.Users = userlist;
            ViewBag.Message = "";
            return View();
        }

        [HttpPost]
        public async Task<JsonResult> GetAvailableRolesForUser(string userName)
        {
            if (string.IsNullOrWhiteSpace(userName))
                return Json(new List<SelectListItem>());

            var user = await _userManager.FindByNameAsync(userName);
            if (user == null) return Json(new List<SelectListItem>());

            var userRoles = await _userManager.GetRolesAsync(user);
            var allRoles = await _context.Roles.OrderBy(r => r.Name).ToListAsync();

            var available = allRoles
                .Where(r => !userRoles.Contains(r.Name ?? string.Empty))
                .Select(r => new SelectListItem { Value = r.Name, Text = r.Name })
                .ToList();

            return Json(available);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string RoleName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(RoleName))
                {
                    TempData["Error"] = "Role name is required!";
                    return View();
                }
                if (await _roleManager.RoleExistsAsync(RoleName))
                {
                    TempData["Error"] = "Role already exists!";
                    return View();
                }
                var result = await _roleManager.CreateAsync(new AspNetRole { Name = RoleName });
                if (result.Succeeded)
                {
                    TempData["Message"] = "Role created successfully!";
                    return RedirectToAction(nameof(Index));
                }
                TempData["Error"] = "Error creating role: " + string.Join(", ", result.Errors.Select(e => e.Description));
                return View();
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error: " + ex.Message;
                return View();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string RoleName)
        {
            try
            {
                var role = await _roleManager.FindByNameAsync(RoleName);
                if (role == null) { TempData["Error"] = "Role not found!"; return RedirectToAction(nameof(Index)); }

                var usersInRole = await _userManager.GetUsersInRoleAsync(RoleName);
                if (usersInRole.Count > 0)
                {
                    TempData["Error"] = $"Cannot delete role '{RoleName}' - it is assigned to {usersInRole.Count} user(s).";
                    return RedirectToAction(nameof(Index));
                }

                var permissions = _context.RolePermissions.Where(p => p.RoleId == role.Id);
                _context.RolePermissions.RemoveRange(permissions);
                await _context.SaveChangesAsync();

                var result = await _roleManager.DeleteAsync(role);
                TempData[result.Succeeded ? "Message" : "Error"] = result.Succeeded
                    ? $"Role '{RoleName}' deleted successfully!"
                    : "Error deleting role: " + string.Join(", ", result.Errors.Select(e => e.Description));

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error deleting role: " + ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        public async Task<IActionResult> Edit(string roleName)
        {
            var role = await _roleManager.FindByNameAsync(roleName);
            if (role == null) return NotFound();
            return View(role);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, string name)
        {
            try
            {
                var role = await _roleManager.FindByIdAsync(id);
                if (role == null) return NotFound();
                role.Name = name;
                var result = await _roleManager.UpdateAsync(role);
                if (result.Succeeded) { TempData["Message"] = "Role updated successfully!"; return RedirectToAction(nameof(Index)); }
                TempData["Error"] = "Error updating role: " + string.Join(", ", result.Errors.Select(e => e.Description));
                return View(role);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error: " + ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RoleAddToUser(string UserName, string RoleName)
        {
            try
            {
                var user = await _userManager.FindByNameAsync(UserName);
                if (user == null) { TempData["Error"] = "User not found!"; return RedirectToAction(nameof(Index)); }
                if (!await _roleManager.RoleExistsAsync(RoleName)) { TempData["Error"] = "Role not found!"; return RedirectToAction(nameof(Index)); }
                if (await _userManager.IsInRoleAsync(user, RoleName)) { TempData["Error"] = "User already has this role!"; return RedirectToAction(nameof(Index)); }

                var result = await _userManager.AddToRoleAsync(user, RoleName);
                TempData[result.Succeeded ? "Message" : "Error"] = result.Succeeded
                    ? "Role added to user successfully!"
                    : "Error adding role: " + string.Join(", ", result.Errors.Select(e => e.Description));
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error: " + ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GetRoles(string UserName)
        {
            var userlist = await _context.Users.OrderBy(u => u.UserName)
                .Select(u => new SelectListItem { Value = u.UserName, Text = u.UserName }).ToListAsync();
            ViewBag.Users = userlist;
            var allRolesList = await _context.Roles.OrderBy(r => r.Name)
                .Select(r => new SelectListItem { Value = r.Name, Text = r.Name }).ToListAsync();
            ViewBag.Roles = allRolesList;

            if (!string.IsNullOrWhiteSpace(UserName))
            {
                var user = await _userManager.FindByNameAsync(UserName);
                if (user != null)
                {
                    var userRoles = await _userManager.GetRolesAsync(user);
                    ViewBag.RolesForThisUser = userRoles.ToList();
                    ViewBag.SelectedUserName = UserName;
                    ViewBag.SelectedUserForDisplay = UserName;
                    ViewBag.UserRoles = userRoles.Select(r => new SelectListItem { Value = r, Text = r }).ToList();
                    ViewBag.Message = "Roles retrieved successfully!";
                }
                else { ViewBag.Message = "User not found!"; }
            }
            return View("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteRoleForUser(string UserName, string RoleName)
        {
            try
            {
                var user = await _userManager.FindByNameAsync(UserName);
                if (user == null) { TempData["Error"] = "User not found!"; return RedirectToAction(nameof(Index)); }
                if (await _userManager.IsInRoleAsync(user, RoleName))
                {
                    var result = await _userManager.RemoveFromRoleAsync(user, RoleName);
                    TempData[result.Succeeded ? "Message" : "Error"] = result.Succeeded
                        ? "Role removed from user successfully!"
                        : "Error removing role: " + string.Join(", ", result.Errors.Select(e => e.Description));
                }
                else { TempData["Error"] = "User does not have this role!"; }
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error: " + ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        private List<string> GetControllerActions()
        {
            var actions = new List<string>();
            string[] allowedControllers = { "ProductCategory", "Product", "Order" };
            var assembly = Assembly.GetExecutingAssembly();
            var controllerTypes = assembly.GetTypes()
                .Where(t => typeof(Controller).IsAssignableFrom(t) && !t.IsAbstract
                    && allowedControllers.Contains(t.Name.Replace("Controller", "")));

            foreach (var type in controllerTypes)
            {
                var methods = type.GetMethods(BindingFlags.Instance | BindingFlags.DeclaredOnly | BindingFlags.Public)
                    .Where(m => typeof(IActionResult).IsAssignableFrom(m.ReturnType)
                             || typeof(Task<IActionResult>).IsAssignableFrom(m.ReturnType));

                foreach (var method in methods)
                {
                    if (method.GetCustomAttribute<NonActionAttribute>() != null) continue;
                    actions.Add(type.Name.Replace("Controller", "") + "-" + method.Name);
                }
            }
            return actions.Distinct().OrderBy(a => a).ToList();
        }

        public async Task<IActionResult> ManagePermission(string roleId)
        {
            var role = await _roleManager.FindByIdAsync(roleId);
            if (role == null) { TempData["Error"] = "Role not found!"; return RedirectToAction(nameof(Index)); }

            ViewBag.RoleName = role.Name;
            ViewBag.RoleId = roleId;
            ViewBag.AllActions = GetControllerActions();

            var currentPermissions = await _context.RolePermissions
                .Where(p => p.RoleId == roleId).ToListAsync();
            return View(currentPermissions);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SavePermission(string roleId, List<string>? selectedActions)
        {
            try
            {
                var role = await _roleManager.FindByIdAsync(roleId);
                if (role == null) { TempData["Error"] = "Role not found!"; return RedirectToAction(nameof(Index)); }

                var oldPermissions = _context.RolePermissions.Where(p => p.RoleId == roleId);
                _context.RolePermissions.RemoveRange(oldPermissions);

                if (selectedActions != null)
                {
                    foreach (var action in selectedActions.Where(a => !string.IsNullOrWhiteSpace(a)))
                    {
                        var split = action.Split('-');
                        if (split.Length == 2)
                        {
                            _context.RolePermissions.Add(new RolePermission
                            {
                                RoleId = roleId,
                                ControllerName = split[0].Trim(),
                                ActionName = split[1].Trim()
                            });
                        }
                    }
                }

                await _context.SaveChangesAsync();

                // Invalidate permission cache for every user in this role so they
                // pick up the new permissions immediately (not after 5-min expiry).
                var usersInRole = await _userManager.GetUsersInRoleAsync(role.Name!);
                foreach (var u in usersInRole)
                    InvalidatePermissionCache(u.Id);

                TempData["Message"] = "Permissions updated for role: " + role.Name;
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error saving permissions: " + ex.Message;
                return RedirectToAction("ManagePermission", new { roleId });
            }
        }

        [HttpPost]
        public async Task<JsonResult> GetUserRolesAjax(string userName)
        {
            if (string.IsNullOrWhiteSpace(userName)) return Json(new List<string>());
            var user = await _userManager.FindByNameAsync(userName);
            if (user == null) return Json(new List<string>());
            var userRoles = await _userManager.GetRolesAsync(user);
            return Json(userRoles.ToList());
        }
    }
}
