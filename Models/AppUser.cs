using Microsoft.AspNetCore.Identity;

namespace CampusTech.Models;

public class AppUser : IdentityUser<int>
{
    public string FullName { get; set; } = string.Empty;
}