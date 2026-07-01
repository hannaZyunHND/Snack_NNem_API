using Microsoft.AspNetCore.Mvc;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;
using Snack_NNem_BE.Repositories.PRO_Product_Translators;

namespace Snack_NNem_BE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PRO_Product_TranslatorsController : BaseController<PRO_Product_Translator>
    {
        private readonly IPRO_Product_TranslatorRepository _proProductTranslatorRepository;

        public PRO_Product_TranslatorsController(
            IBaseRepository<PRO_Product_Translator> baseRepository,
            IPRO_Product_TranslatorRepository proProductTranslatorRepository,
            IConfiguration configuration,
            IWebHostEnvironment environment)
            : base(baseRepository, configuration, environment)
        {
            _proProductTranslatorRepository = proProductTranslatorRepository;
        }

        [HttpGet]
        [Route("getByProductId/{productId}")]
        public async Task<IActionResult> GetByProductIdAsync(int productId)
        {
            var response = await _proProductTranslatorRepository.GetByProductIdAsync(productId);
            return Ok(response);
        }

        [HttpGet]
        [Route("getByProductIdAndLanguageId/{productId}/{languageId}")]
        public async Task<IActionResult> GetByProductIdAndLanguageIdAsync(int productId, int languageId)
        {
            var response = await _proProductTranslatorRepository.GetByProductIdAndLanguageIdAsync(productId, languageId);
            if (response == null)
            {
                return NotFound(new { success = false, message = "Không tìm thấy PRO_Product_Translator" });
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("createOrGetByProductIdAndLanguage/{productId}/{languageId}")]
        public async Task<IActionResult> CreateOrGetByProductIdAndLanguageAsync(int productId, int languageId)
        {
            var response = await _proProductTranslatorRepository.CreateOrGetByProductIdAndLanguageAsync(productId, languageId);
            return Ok(response);
        }
    }
}
