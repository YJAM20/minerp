using Microsoft.AspNetCore.Identity;

namespace MiniERP.Models;

public sealed class ApplicationUser : IdentityUser
{
    public bool IsActive { get; set; } = true;
}
