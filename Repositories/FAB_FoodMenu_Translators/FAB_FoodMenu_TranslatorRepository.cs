using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Snack_NNem_BE.Data;
using Snack_NNem_BE.Models;

namespace Snack_NNem_BE.Repositories.FAB_FoodMenu_Translators
{
    public interface IFAB_FoodMenu_TranslatorRepository : IBaseRepository<FAB_FoodMenu_Translator>
    {
        Task<List<FAB_FoodMenu_Translator>> GetByFoodMenuIdAsync(int foodMenuId);
        Task<FAB_FoodMenu_Translator?> GetByFoodMenuIdAndLanguageIdAsync(int foodMenuId, int languageId);
        Task<FAB_FoodMenu_Translator> CreateOrGetByFoodMenuIdAndLanguageAsync(int foodMenuId, int languageId);
    }

    public class FAB_FoodMenu_TranslatorRepository : BaseRepository<FAB_FoodMenu_Translator>, IFAB_FoodMenu_TranslatorRepository
    {
        public FAB_FoodMenu_TranslatorRepository(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment webHostEnvironment)
            : base(context, userManager, httpContextAccessor, webHostEnvironment)
        {
        }

        public Task<List<FAB_FoodMenu_Translator>> GetByFoodMenuIdAsync(int foodMenuId)
        {
            return GetQueryable()
                .Where(x => x.FoodMenuId == foodMenuId)
                .OrderByDescending(x => x.Id)
                .ToListAsync();
        }

        public Task<FAB_FoodMenu_Translator?> GetByFoodMenuIdAndLanguageIdAsync(int foodMenuId, int languageId)
        {
            return GetQueryable()
                .Where(x => x.FoodMenuId == foodMenuId && x.LanguageId == languageId)
                .OrderByDescending(x => x.Id)
                .FirstOrDefaultAsync();
        }

        public async Task<FAB_FoodMenu_Translator> CreateOrGetByFoodMenuIdAndLanguageAsync(int foodMenuId, int languageId)
        {
            var existed = await GetByFoodMenuIdAndLanguageIdAsync(foodMenuId, languageId);
            if (existed != null) return existed;

            var created = new FAB_FoodMenu_Translator
            {
                FoodMenuId = foodMenuId,
                LanguageId = languageId
            };

            return await CreateAsync(created);
        }
    }
}
