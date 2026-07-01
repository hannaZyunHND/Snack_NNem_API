using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Snack_NNem_BE.Data;
using Snack_NNem_BE.Models;

namespace Snack_NNem_BE.Repositories.POST_PostInCategories
{
    public interface IPOST_PostInCategoryRepository : IBaseRepository<POST_PostInCategory>
    {
    }

    public class POST_PostInCategoryRepository : BaseRepository<POST_PostInCategory>, IPOST_PostInCategoryRepository
    {
        public POST_PostInCategoryRepository(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment webHostEnvironment)
            : base(context, userManager, httpContextAccessor, webHostEnvironment)
        {
        }
    }
}
