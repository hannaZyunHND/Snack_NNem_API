using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Snack_NNem_BE.Data;
using Snack_NNem_BE.Models;

namespace Snack_NNem_BE.Repositories.PRO_PromotionCampaign_Translators
{
    public interface IPRO_PromotionCampaign_TranslatorRepository : IBaseRepository<PRO_PromotionCampaign_Translator>
    {
        Task<List<PRO_PromotionCampaign_Translator>> GetByPromotionCampaignIdAsync(int promotionCampaignId);
        Task<PRO_PromotionCampaign_Translator?> GetByPromotionCampaignIdAndLanguageIdAsync(int promotionCampaignId, int languageId);
        Task<PRO_PromotionCampaign_Translator> CreateOrGetByPromotionCampaignIdAndLanguageAsync(int promotionCampaignId, int languageId);
    }

    public class PRO_PromotionCampaign_TranslatorRepository : BaseRepository<PRO_PromotionCampaign_Translator>, IPRO_PromotionCampaign_TranslatorRepository
    {
        public PRO_PromotionCampaign_TranslatorRepository(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment webHostEnvironment)
            : base(context, userManager, httpContextAccessor, webHostEnvironment)
        {
        }

        public Task<List<PRO_PromotionCampaign_Translator>> GetByPromotionCampaignIdAsync(int promotionCampaignId)
        {
            return GetQueryable()
                .Where(x => x.PromotionCampaignId == promotionCampaignId)
                .OrderByDescending(x => x.Id)
                .ToListAsync();
        }

        public Task<PRO_PromotionCampaign_Translator?> GetByPromotionCampaignIdAndLanguageIdAsync(int promotionCampaignId, int languageId)
        {
            return GetQueryable()
                .Where(x => x.PromotionCampaignId == promotionCampaignId && x.LanguageId == languageId)
                .OrderByDescending(x => x.Id)
                .FirstOrDefaultAsync();
        }

        public async Task<PRO_PromotionCampaign_Translator> CreateOrGetByPromotionCampaignIdAndLanguageAsync(int promotionCampaignId, int languageId)
        {
            var existed = await GetByPromotionCampaignIdAndLanguageIdAsync(promotionCampaignId, languageId);
            if (existed != null) return existed;

            var created = new PRO_PromotionCampaign_Translator
            {
                PromotionCampaignId = promotionCampaignId,
                LanguageId = languageId
            };

            return await CreateAsync(created);
        }
    }
}
