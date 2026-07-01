using Microsoft.AspNetCore.Mvc;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;
using Snack_NNem_BE.Repositories.MENU_HeaderMenu_Translators;

namespace Snack_NNem_BE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MENU_HeaderMenu_TranslatorsController : BaseController<MENU_HeaderMenu_Translator>
    {
        private readonly IMENU_HeaderMenu_TranslatorRepository _menuHeaderMenuTranslatorRepository;

        public MENU_HeaderMenu_TranslatorsController(
            IBaseRepository<MENU_HeaderMenu_Translator> baseRepository,
            IMENU_HeaderMenu_TranslatorRepository menuHeaderMenuTranslatorRepository,
            IConfiguration configuration,
            IWebHostEnvironment environment)
            : base(baseRepository, configuration, environment)
        {
            _menuHeaderMenuTranslatorRepository = menuHeaderMenuTranslatorRepository;
        }

        [HttpGet]
        [Route("getByMenuId/{menuId}")]
        public async Task<IActionResult> GetByMenuIdAsync(int menuId)
        {
            var response = await _menuHeaderMenuTranslatorRepository.GetByMenuIdAsync(menuId);
            return Ok(response);
        }

        [HttpGet]
        [Route("getByMenuIdAndLanguageId/{menuId}/{languageId}")]
        public async Task<IActionResult> GetByMenuIdAndLanguageIdAsync(int menuId, int languageId)
        {
            var response = await _menuHeaderMenuTranslatorRepository.GetByMenuIdAndLanguageIdAsync(menuId, languageId);
            if (response == null)
            {
                return NotFound(new { success = false, message = "Không tìm thấy MENU_HeaderMenu_Translator" });
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("createOrGetByMenuIdAndLanguage/{menuId}/{languageId}")]
        public async Task<IActionResult> CreateOrGetByMenuIdAndLanguageAsync(int menuId, int languageId)
        {
            var response = await _menuHeaderMenuTranslatorRepository.CreateOrGetByMenuIdAndLanguageAsync(menuId, languageId);
            return Ok(response);
        }
    }
}

