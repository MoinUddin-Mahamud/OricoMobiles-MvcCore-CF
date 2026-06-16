using Microsoft.AspNetCore.Identity;

namespace OricoMobiles_MvcCore_CF.Models;

public partial class AspNetRole : IdentityRole
{
    public virtual ICollection<AspNetUser> Users { get; set; } = new List<AspNetUser>();
    public virtual ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}
