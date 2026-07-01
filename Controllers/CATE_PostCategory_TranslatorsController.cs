using Microsoft.AspNetCore.Mvc;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;
using Snack_NNem_BE.Repositories.CATE_PostCategory_Translators;

namespace Snack_NNem_BE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CATE_PostCategory_TranslatorsController : BaseController<CATE_PostCategory_Translator>
    {
        private readonly ICATE_PostCategory_TranslatorRepository _catePostCategoryTranslatorRepository;

        public CATE_PostCategory_TranslatorsController(
            IBaseRepository<CATE_PostCategory_Translator> baseRepository,
            ICATE_PostCategory_TranslatorRepository catePostCategoryTranslatorRepository,
            IConfiguration configuration,
            IWebHostEnvironment environment)
            : base(baseRepository, configuration, environment)
        {
            _catePostCategoryTranslatorRepository = catePostCategoryTranslatorRepository;
        }

        [HttpGet]
        [Route("getByPostCategoryId/{postCategoryId}")]
        public async Task<IActionResult> GetByPostCategoryIdAsync(int postCategoryId)
        {
            var response = await _catePostCategoryTranslatorRepository.GetByPostCategoryIdAsync(postCategoryId);
            return Ok(response);
        }

        [HttpPost]
        [Route("createOrGetByPostCategoryIdAndLanguage/{postCategoryId}/{languageId}")]
        public async Task<IActionResult> CreateOrGetByPostCategoryIdAndLanguageAsync(int postCategoryId, int languageId)
        {
            var response = await _catePostCategoryTranslatorRepository.CreateOrGetByPostCategoryIdAndLanguageAsync(postCategoryId, languageId);
            return Ok(response);
        }
    }
}
