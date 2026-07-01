using Microsoft.AspNetCore.Mvc;
using Snack_NNem_BE.DTOs.CMS.CONF_WebsiteConfig_Translators;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;
using Snack_NNem_BE.Repositories.CONF_WebsiteConfig_Translators;
using Snack_NNem_BE.Services.CMS;

namespace Snack_NNem_BE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CONF_WebsiteConfig_TranslatorsController : BaseController<CONF_WebsiteConfig_Translator>
    {
        private readonly ICONF_WebsiteConfig_TranslatorRepository _confWebsiteConfigTranslatorRepository;
        private readonly ICONF_WebsiteConfig_TranslatorService _confWebsiteConfigTranslatorService;

        public CONF_WebsiteConfig_TranslatorsController(
            IBaseRepository<CONF_WebsiteConfig_Translator> baseRepository,
            ICONF_WebsiteConfig_TranslatorRepository confWebsiteConfigTranslatorRepository,
            ICONF_WebsiteConfig_TranslatorService confWebsiteConfigTranslatorService,
            IConfiguration configuration,
            IWebHostEnvironment environment)
            : base(baseRepository, configuration, environment)
        {
            _confWebsiteConfigTranslatorRepository = confWebsiteConfigTranslatorRepository;
            _confWebsiteConfigTranslatorService = confWebsiteConfigTranslatorService;
        }

        [HttpGet]
        [Route("getByWebsiteConfigId/{websiteConfigId}")]
        public async Task<IActionResult> GetByWebsiteConfigIdAsync(int websiteConfigId)
        {
            var response = await _confWebsiteConfigTranslatorRepository.GetByWebsiteConfigIdAsync(websiteConfigId);
            return Ok(response);
        }

        [HttpPost]
        [Route("createOrGetByWebsiteConfigIdAndLanguage/{websiteConfigId}/{languageId}")]
        public async Task<IActionResult> CreateOrGetByWebsiteConfigIdAndLanguageAsync(int websiteConfigId, int languageId)
        {
            var response = await _confWebsiteConfigTranslatorRepository.CreateOrGetByWebsiteConfigIdAndLanguageAsync(websiteConfigId, languageId);
            return Ok(response);
        }

        [HttpPost]
        [Route("updateWithFile")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateWithFileAsync([FromForm] CONF_WebsiteConfig_TranslatorUpdateWithFileRequestDTO request, CancellationToken cancellationToken)
        {
            var response = await _confWebsiteConfigTranslatorService.UpdateWithFileAsync(request, cancellationToken);
            if (response == null)
            {
                return NotFound(new { success = false, message = "Không tìm thấy CONF_WebsiteConfig_Translator" });
            }
            return Ok(response);
        }
    }
}
