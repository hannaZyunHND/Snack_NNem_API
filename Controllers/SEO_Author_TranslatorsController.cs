using Microsoft.AspNetCore.Mvc;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;
using Snack_NNem_BE.Repositories.SEO_Author_Translators;

namespace Snack_NNem_BE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SEO_Author_TranslatorsController : BaseController<SEO_Author_Translator>
    {
        private readonly ISEO_Author_TranslatorRepository _seoAuthorTranslatorRepository;

        public SEO_Author_TranslatorsController(
            IBaseRepository<SEO_Author_Translator> baseRepository,
            ISEO_Author_TranslatorRepository seoAuthorTranslatorRepository,
            IConfiguration configuration,
            IWebHostEnvironment environment)
            : base(baseRepository, configuration, environment)
        {
            _seoAuthorTranslatorRepository = seoAuthorTranslatorRepository;
        }

        [HttpGet]
        [Route("getByAuthorId/{authorId}")]
        public async Task<IActionResult> GetByAuthorIdAsync(int authorId)
        {
            var response = await _seoAuthorTranslatorRepository.GetByAuthorIdAsync(authorId);
            return Ok(response);
        }

        [HttpPost]
        [Route("createOrGetByAuthorIdAndLanguage/{authorId}/{languageId}")]
        public async Task<IActionResult> CreateOrGetByAuthorIdAndLanguageAsync(int authorId, int languageId)
        {
            var response = await _seoAuthorTranslatorRepository.CreateOrGetByAuthorIdAndLanguageAsync(authorId, languageId);
            return Ok(response);
        }
    }
}
