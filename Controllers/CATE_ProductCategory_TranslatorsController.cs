using Microsoft.AspNetCore.Mvc;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;
using Snack_NNem_BE.Repositories.CATE_ProductCategory_Translators;

namespace Snack_NNem_BE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CATE_ProductCategory_TranslatorsController : BaseController<CATE_ProductCategory_Translator>
    {
        private readonly ICATE_ProductCategory_TranslatorRepository _cateProductCategoryTranslatorRepository;

        public CATE_ProductCategory_TranslatorsController(
            IBaseRepository<CATE_ProductCategory_Translator> baseRepository,
            ICATE_ProductCategory_TranslatorRepository cateProductCategoryTranslatorRepository,
            IConfiguration configuration,
            IWebHostEnvironment environment)
            : base(baseRepository, configuration, environment)
        {
            _cateProductCategoryTranslatorRepository = cateProductCategoryTranslatorRepository;
        }

        [HttpGet]
        [Route("getByProductCategoryId/{productCategoryId}")]
        public async Task<IActionResult> GetByProductCategoryIdAsync(int productCategoryId)
        {
            var response = await _cateProductCategoryTranslatorRepository.GetByProductCategoryIdAsync(productCategoryId);
            return Ok(response);
        }

        [HttpPost]
        [Route("createOrGetByProductCategoryIdAndLanguage/{productCategoryId}/{languageId}")]
        public async Task<IActionResult> CreateOrGetByProductCategoryIdAndLanguageAsync(int productCategoryId, int languageId)
        {
            var response = await _cateProductCategoryTranslatorRepository.CreateOrGetByProductCategoryIdAndLanguageAsync(productCategoryId, languageId);
            return Ok(response);
        }
    }
}
