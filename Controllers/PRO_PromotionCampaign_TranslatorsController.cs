using Microsoft.AspNetCore.Mvc;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;
using Snack_NNem_BE.Repositories.PRO_PromotionCampaign_Translators;

namespace Snack_NNem_BE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PRO_PromotionCampaign_TranslatorsController : BaseController<PRO_PromotionCampaign_Translator>
    {
        private readonly IPRO_PromotionCampaign_TranslatorRepository _translatorRepository;

        public PRO_PromotionCampaign_TranslatorsController(
            IBaseRepository<PRO_PromotionCampaign_Translator> baseRepository,
            IPRO_PromotionCampaign_TranslatorRepository translatorRepository,
            IConfiguration configuration,
            IWebHostEnvironment environment)
            : base(baseRepository, configuration, environment)
        {
            _translatorRepository = translatorRepository;
        }

        [HttpGet]
        [Route("getByPromotionCampaignId/{promotionCampaignId}")]
        public async Task<IActionResult> GetByPromotionCampaignIdAsync(int promotionCampaignId)
        {
            var response = await _translatorRepository.GetByPromotionCampaignIdAsync(promotionCampaignId);
            return Ok(response);
        }

        [HttpGet]
        [Route("getByPromotionCampaignIdAndLanguageId/{promotionCampaignId}/{languageId}")]
        public async Task<IActionResult> GetByPromotionCampaignIdAndLanguageIdAsync(int promotionCampaignId, int languageId)
        {
            var response = await _translatorRepository.GetByPromotionCampaignIdAndLanguageIdAsync(promotionCampaignId, languageId);
            if (response == null)
            {
                return NotFound(new { success = false, message = "Không tìm thấy PRO_PromotionCampaign_Translator" });
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("createOrGetByPromotionCampaignIdAndLanguage/{promotionCampaignId}/{languageId}")]
        public async Task<IActionResult> CreateOrGetByPromotionCampaignIdAndLanguageAsync(int promotionCampaignId, int languageId)
        {
            var response = await _translatorRepository.CreateOrGetByPromotionCampaignIdAndLanguageAsync(promotionCampaignId, languageId);
            return Ok(response);
        }
    }
}
