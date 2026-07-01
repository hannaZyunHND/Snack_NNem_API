using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Snack_NNem_BE.Data;
using Snack_NNem_BE.Models;

namespace Snack_NNem_BE.Repositories.CONF_WebsiteConfig_Translators
{
    public interface ICONF_WebsiteConfig_TranslatorRepository : IBaseRepository<CONF_WebsiteConfig_Translator>
    {
        Task<List<CONF_WebsiteConfig_Translator>> GetByWebsiteConfigIdAsync(int websiteConfigId);
        Task<CONF_WebsiteConfig_Translator> CreateOrGetByWebsiteConfigIdAndLanguageAsync(int websiteConfigId, int languageId);
    }

    public class CONF_WebsiteConfig_TranslatorRepository : BaseRepository<CONF_WebsiteConfig_Translator>, ICONF_WebsiteConfig_TranslatorRepository
    {
        public CONF_WebsiteConfig_TranslatorRepository(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment webHostEnvironment)
            : base(context, userManager, httpContextAccessor, webHostEnvironment)
        {
        }

        public Task<List<CONF_WebsiteConfig_Translator>> GetByWebsiteConfigIdAsync(int websiteConfigId)
        {
            return GetQueryable()
                .Where(x => x.WebsiteConfigId == websiteConfigId)
                .ToListAsync();
        }

        public async Task<CONF_WebsiteConfig_Translator> CreateOrGetByWebsiteConfigIdAndLanguageAsync(int websiteConfigId, int languageId)
        {
            var existing = await GetQueryable()
                .FirstOrDefaultAsync(x => x.WebsiteConfigId == websiteConfigId && x.LanguageId == languageId);

            if (existing != null) return existing;

            var created = new CONF_WebsiteConfig_Translator
            {
                WebsiteConfigId = websiteConfigId,
                LanguageId = languageId
            };
            return await CreateAsync(created);
        }
    }
}
