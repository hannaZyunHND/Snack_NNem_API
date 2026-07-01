using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Snack_NNem_BE.Data;
using Snack_NNem_BE.Models;

namespace Snack_NNem_BE.Repositories.PRO_ProductInCategories
{
    public interface IPRO_ProductInCategoryRepository : IBaseRepository<PRO_ProductInCategory>
    {
    }

    public class PRO_ProductInCategoryRepository : BaseRepository<PRO_ProductInCategory>, IPRO_ProductInCategoryRepository
    {
        public PRO_ProductInCategoryRepository(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment webHostEnvironment)
            : base(context, userManager, httpContextAccessor, webHostEnvironment)
        {
        }
    }
}
