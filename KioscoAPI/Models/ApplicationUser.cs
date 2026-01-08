using Microsoft.AspNetCore.Identity;

namespace KioscoAPI.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
    }
}
