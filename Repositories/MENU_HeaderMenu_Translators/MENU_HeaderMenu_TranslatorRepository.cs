using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Snack_NNem_BE.Data;
using Snack_NNem_BE.Models;

namespace Snack_NNem_BE.Repositories.MENU_HeaderMenu_Translators
{
    public interface IMENU_HeaderMenu_TranslatorRepository : IBaseRepository<MENU_HeaderMenu_Translator>
    {
        Task<List<MENU_HeaderMenu_Translator>> GetByMenuIdAsync(int menuId);
        Task<MENU_HeaderMenu_Translator?> GetByMenuIdAndLanguageIdAsync(int menuId, int languageId);
        Task<MENU_HeaderMenu_Translator> CreateOrGetByMenuIdAndLanguageAsync(int menuId, int languageId);
    }

    public class MENU_HeaderMenu_TranslatorRepository : BaseRepository<MENU_HeaderMenu_Translator>, IMENU_HeaderMenu_TranslatorRepository
    {
        public MENU_HeaderMenu_TranslatorRepository(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment webHostEnvironment)
            : base(context, userManager, httpContextAccessor, webHostEnvironment)
        {
        }

        public Task<List<MENU_HeaderMenu_Translator>> GetByMenuIdAsync(int menuId)
        {
            return GetQueryable()
                .Where(x => x.MenuId == menuId)
                .OrderByDescending(x => x.Id)
                .ToListAsync();
        }

        public Task<MENU_HeaderMenu_Translator?> GetByMenuIdAndLanguageIdAsync(int menuId, int languageId)
        {
            return GetQueryable()
                .Where(x => x.MenuId == menuId && x.LanguageId == languageId)
                .OrderByDescending(x => x.Id)
                .FirstOrDefaultAsync();
        }

        public async Task<MENU_HeaderMenu_Translator> CreateOrGetByMenuIdAndLanguageAsync(int menuId, int languageId)
        {
            var existed = await GetByMenuIdAndLanguageIdAsync(menuId, languageId);
            if (existed != null) return existed;

            var created = new MENU_HeaderMenu_Translator
            {
                MenuId = menuId,
                LanguageId = languageId
            };

            return await CreateAsync(created);
        }
    }
}

