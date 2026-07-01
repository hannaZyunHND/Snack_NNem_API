using Microsoft.AspNetCore.Identity;

namespace Snack_NNem_BE.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? Avatar { get; set; }
        public string? ExtraProperties { get; set; }
    }
}
