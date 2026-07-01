using Microsoft.AspNetCore.Mvc;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;
using Snack_NNem_BE.Repositories.FAB_FoodMenu_Translators;

namespace Snack_NNem_BE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FAB_FoodMenu_TranslatorsController : BaseController<FAB_FoodMenu_Translator>
    {
        private readonly IFAB_FoodMenu_TranslatorRepository _foodMenuTranslatorRepository;

        public FAB_FoodMenu_TranslatorsController(
            IBaseRepository<FAB_FoodMenu_Translator> baseRepository,
            IFAB_FoodMenu_TranslatorRepository foodMenuTranslatorRepository,
            IConfiguration configuration,
            IWebHostEnvironment environment)
            : base(baseRepository, configuration, environment)
        {
            _foodMenuTranslatorRepository = foodMenuTranslatorRepository;
        }

        [HttpGet]
        [Route("getByFoodMenuId/{foodMenuId}")]
        public async Task<IActionResult> GetByFoodMenuIdAsync(int foodMenuId)
        {
            var response = await _foodMenuTranslatorRepository.GetByFoodMenuIdAsync(foodMenuId);
            return Ok(response);
        }

        [HttpGet]
        [Route("getByFoodMenuIdAndLanguageId/{foodMenuId}/{languageId}")]
        public async Task<IActionResult> GetByFoodMenuIdAndLanguageIdAsync(int foodMenuId, int languageId)
        {
            var response = await _foodMenuTranslatorRepository.GetByFoodMenuIdAndLanguageIdAsync(foodMenuId, languageId);
            if (response == null)
            {
                return NotFound(new { success = false, message = "Không tìm thấy FAB_FoodMenu_Translator" });
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("createOrGetByFoodMenuIdAndLanguage/{foodMenuId}/{languageId}")]
        public async Task<IActionResult> CreateOrGetByFoodMenuIdAndLanguageAsync(int foodMenuId, int languageId)
        {
            var response = await _foodMenuTranslatorRepository.CreateOrGetByFoodMenuIdAndLanguageAsync(foodMenuId, languageId);
            return Ok(response);
        }
    }
}
