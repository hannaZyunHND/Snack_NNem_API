using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Snack_NNem_BE.Data;
using Snack_NNem_BE.Models;

namespace Snack_NNem_BE.Repositories.FAB_FoodMenuDetails
{
    public interface IFAB_FoodMenuDetailRepository : IBaseRepository<FAB_FoodMenuDetail>
    {
        Task<List<FAB_FoodMenuDetail>> GetMenuDetailByFoodMenuIdAsync(int foodMenuId);
    }

    public class FAB_FoodMenuDetailRepository : BaseRepository<FAB_FoodMenuDetail>, IFAB_FoodMenuDetailRepository
    {
        public FAB_FoodMenuDetailRepository(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment webHostEnvironment)
            : base(context, userManager, httpContextAccessor, webHostEnvironment)
        {
        }

        public Task<List<FAB_FoodMenuDetail>> GetMenuDetailByFoodMenuIdAsync(int foodMenuId)
        {
            return GetQueryable()
                .Where(x => x.FoodMenuId == foodMenuId)
                .OrderBy(x => x.DisplayOrder ?? int.MaxValue)
                .ThenByDescending(x => x.Id)
                .ToListAsync();
        }
    }
}
