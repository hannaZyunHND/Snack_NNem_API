using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Snack_NNem_BE.Data;
using Snack_NNem_BE.Models;

namespace Snack_NNem_BE.Repositories.PRO_ComboInProduct_Translators
{
    public interface IPRO_ComboInProduct_TranslatorRepository : IBaseRepository<PRO_ComboInProduct_Translator>
    {
        Task<List<PRO_ComboInProduct_Translator>> GetByComboIdAsync(int comboId);
        Task<PRO_ComboInProduct_Translator?> GetByComboIdAndLanguageIdAsync(int comboId, int languageId);
        Task<PRO_ComboInProduct_Translator> CreateOrGetByComboIdAndLanguageAsync(int comboId, int languageId);
    }

    public class PRO_ComboInProduct_TranslatorRepository : BaseRepository<PRO_ComboInProduct_Translator>, IPRO_ComboInProduct_TranslatorRepository
    {
        public PRO_ComboInProduct_TranslatorRepository(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment webHostEnvironment)
            : base(context, userManager, httpContextAccessor, webHostEnvironment)
        {
        }

        public Task<List<PRO_ComboInProduct_Translator>> GetByComboIdAsync(int comboId)
        {
            return GetQueryable()
                .Where(x => x.ComboId == comboId)
                .OrderByDescending(x => x.Id)
                .ToListAsync();
        }

        public Task<PRO_ComboInProduct_Translator?> GetByComboIdAndLanguageIdAsync(int comboId, int languageId)
        {
            return GetQueryable()
                .Where(x => x.ComboId == comboId && x.LanguageId == languageId)
                .OrderByDescending(x => x.Id)
                .FirstOrDefaultAsync();
        }

        public async Task<PRO_ComboInProduct_Translator> CreateOrGetByComboIdAndLanguageAsync(int comboId, int languageId)
        {
            var existed = await GetByComboIdAndLanguageIdAsync(comboId, languageId);
            if (existed != null) return existed;

            var created = new PRO_ComboInProduct_Translator
            {
                ComboId = comboId,
                LanguageId = languageId
            };

            return await CreateAsync(created);
        }
    }
}

