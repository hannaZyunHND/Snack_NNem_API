using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Snack_NNem_BE.Data;
using Snack_NNem_BE.Models;

namespace Snack_NNem_BE.Repositories.FAB_FoodMenus
{
    public interface IFAB_FoodMenuRepository : IBaseRepository<FAB_FoodMenu>
    {
    }

    public class FAB_FoodMenuRepository : BaseRepository<FAB_FoodMenu>, IFAB_FoodMenuRepository
    {
        public FAB_FoodMenuRepository(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment webHostEnvironment)
            : base(context, userManager, httpContextAccessor, webHostEnvironment)
        {
        }
    }
}
