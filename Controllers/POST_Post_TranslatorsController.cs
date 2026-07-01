using Microsoft.AspNetCore.Mvc;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;
using Snack_NNem_BE.Repositories.POST_Post_Translators;

namespace Snack_NNem_BE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class POST_Post_TranslatorsController : BaseController<POST_Post_Translator>
    {
        private readonly IPOST_Post_TranslatorRepository _postPostTranslatorRepository;

        public POST_Post_TranslatorsController(
            IBaseRepository<POST_Post_Translator> baseRepository,
            IPOST_Post_TranslatorRepository postPostTranslatorRepository,
            IConfiguration configuration,
            IWebHostEnvironment environment)
            : base(baseRepository, configuration, environment)
        {
            _postPostTranslatorRepository = postPostTranslatorRepository;
        }

        [HttpGet]
        [Route("getByPostId/{postId}")]
        public async Task<IActionResult> GetByPostIdAsync(int postId)
        {
            var response = await _postPostTranslatorRepository.GetByPostIdAsync(postId);
            return Ok(response);
        }

        [HttpGet]
        [Route("getByPostIdAndLanguageId/{postId}/{languageId}")]
        public async Task<IActionResult> GetByPostIdAndLanguageIdAsync(int postId, int languageId)
        {
            var response = await _postPostTranslatorRepository.GetByPostIdAndLanguageIdAsync(postId, languageId);
            if (response == null)
            {
                return NotFound(new { success = false, message = "Không tìm thấy POST_Post_Translator" });
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("createOrGetByPostIdAndLanguage/{postId}/{languageId}")]
        public async Task<IActionResult> CreateOrGetByPostIdAndLanguageAsync(int postId, int languageId)
        {
            var response = await _postPostTranslatorRepository.CreateOrGetByPostIdAndLanguageAsync(postId, languageId);
            return Ok(response);
        }
    }
}
