using OricoMobiles_MvcCore_CF.Models;

namespace OricoMobiles_MvcCore_CF.Helpers
{
    public static class PermissionHelper
    {
        public static bool HasPermission(List<RolePermission>? permissions, string controllerName, string actionName, bool isAdmin)
        {
            if (isAdmin) return true;
            return permissions?.Any(p =>
                p.ControllerName.Equals(controllerName, StringComparison.OrdinalIgnoreCase) &&
                p.ActionName.Equals(actionName, StringComparison.OrdinalIgnoreCase)) ?? false;
        }

        public static bool HasAnyPermission(List<RolePermission>? permissions, string controllerName, string[] actionNames, bool isAdmin)
        {
            if (isAdmin) return true;
            if (permissions == null || actionNames == null || actionNames.Length == 0) return false;
            return permissions.Any(p =>
                p.ControllerName.Equals(controllerName, StringComparison.OrdinalIgnoreCase) &&
                actionNames.Any(a => p.ActionName.Equals(a, StringComparison.OrdinalIgnoreCase)));
        }
    }
}
