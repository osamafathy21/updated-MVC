using Microsoft.AspNetCore.Identity;

namespace WebApplication1.Infrastructure.Identity
{
    public class ApplicationUser : IdentityUser
    {
        // Add any custom properties for your user here
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
    }
}
