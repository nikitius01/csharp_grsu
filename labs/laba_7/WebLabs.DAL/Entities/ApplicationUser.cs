using Microsoft.AspNetCore.Identity;

namespace WebLabs.DAL.Entities;

public sealed class ApplicationUser : IdentityUser
{
    public string DisplayName { get; set; } = "";
}
