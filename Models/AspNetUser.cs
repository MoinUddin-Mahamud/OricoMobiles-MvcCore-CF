using Microsoft.AspNetCore.Identity;

namespace OricoMobiles_MvcCore_CF.Models;

public partial class AspNetUser : IdentityUser
{
    public virtual ICollection<AspNetRole> Roles { get; set; } = new List<AspNetRole>();
}
