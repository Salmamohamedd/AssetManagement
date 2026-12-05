using Microsoft.AspNetCore.Identity;

namespace AssetManagement.DAL.Models.IdentityModule
{
    public class ApplicationUser: IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
    }
}
