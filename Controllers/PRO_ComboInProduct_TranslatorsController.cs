using Microsoft.AspNetCore.Mvc;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;
using Snack_NNem_BE.Repositories.PRO_ComboInProduct_Translators;

namespace Snack_NNem_BE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PRO_ComboInProduct_TranslatorsController : BaseController<PRO_ComboInProduct_Translator>
    {
        private readonly IPRO_ComboInProduct_TranslatorRepository _comboTranslatorRepository;

        public PRO_ComboInProduct_TranslatorsController(
            IBaseRepository<PRO_ComboInProduct_Translator> baseRepository,
            IPRO_ComboInProduct_TranslatorRepository comboTranslatorRepository,
            IConfiguration configuration,
            IWebHostEnvironment environment)
            : base(baseRepository, configuration, environment)
        {
            _comboTranslatorRepository = comboTranslatorRepository;
        }

        [HttpGet]
        [Route("getByComboId/{comboId}")]
        public async Task<IActionResult> GetByComboIdAsync(int comboId)
        {
            var response = await _comboTranslatorRepository.GetByComboIdAsync(comboId);
            return Ok(response);
        }

        [HttpGet]
        [Route("getByComboIdAndLanguageId/{comboId}/{languageId}")]
        public async Task<IActionResult> GetByComboIdAndLanguageIdAsync(int comboId, int languageId)
        {
            var response = await _comboTranslatorRepository.GetByComboIdAndLanguageIdAsync(comboId, languageId);
            if (response == null)
            {
                return NotFound(new { success = false, message = "Không tìm thấy PRO_ComboInProduct_Translator" });
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("createOrGetByComboIdAndLanguage/{comboId}/{languageId}")]
        public async Task<IActionResult> CreateOrGetByComboIdAndLanguageAsync(int comboId, int languageId)
        {
            var response = await _comboTranslatorRepository.CreateOrGetByComboIdAndLanguageAsync(comboId, languageId);
            return Ok(response);
        }
    }
}

