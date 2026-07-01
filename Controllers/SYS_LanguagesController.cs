using Microsoft.AspNetCore.Mvc;
using Snack_NNem_BE.DTOs.CMS.SYS_Languages;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;
using Snack_NNem_BE.Repositories.SYS_Languages;
using Snack_NNem_BE.Services.CMS;

namespace Snack_NNem_BE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SYS_LanguagesController : BaseController<SYS_Language>
    {
        private readonly ISYS_LanguageRepository _sysLanguageRepository;
        private readonly ISYS_LanguageService _sysLanguageService;

        public SYS_LanguagesController(
            IBaseRepository<SYS_Language> baseRepository,
            ISYS_LanguageRepository sysLanguageRepository,
            ISYS_LanguageService sysLanguageService,
            IConfiguration configuration,
            IWebHostEnvironment environment)
            : base(baseRepository, configuration, environment)
        {
            _sysLanguageRepository = sysLanguageRepository;
            _sysLanguageService = sysLanguageService;
        }

        [HttpGet]
        [Route("getMainLanguage")]
        public async Task<IActionResult> GetMainLanguageAsync()
        {
            var response = await _sysLanguageRepository.GetMainLanguageAsync();
            return Ok(response);
        }

        [HttpPost]
        [Route("setMainLanguage/{languageId}")]
        public async Task<IActionResult> SetMainLanguageAsync(int languageId)
        {
            var response = await _sysLanguageRepository.SetMainLanguageAsync(languageId);
            if (response == null)
            {
                return NotFound(new { success = false, message = "Không tìm thấy SYS_Language" });
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("createWithFile")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateWithFileAsync([FromForm] SYS_LanguageCreateWithFileRequestDTO request, CancellationToken cancellationToken)
        {
            var response = await _sysLanguageService.CreateWithFileAsync(request, cancellationToken);
            return Ok(response);
        }

        [HttpPost]
        [Route("updateWithFile")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateWithFileAsync([FromForm] SYS_LanguageUpdateWithFileRequestDTO request, CancellationToken cancellationToken)
        {
            var response = await _sysLanguageService.UpdateWithFileAsync(request, cancellationToken);
            if (response == null)
            {
                return NotFound(new { success = false, message = "Không tìm thấy SYS_Language" });
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("createOrGetLanguage")]
        public async Task<IActionResult> CreateOrGetLanguageAsync([FromBody] SYS_LanguageCreateOrGetRequestDTO request)
        {
            if (string.IsNullOrWhiteSpace(request?.TwoDigitCode))
            {
                return BadRequest(new { success = false, message = "TwoDigitCode không được để trống" });
            }

            var response = await _sysLanguageRepository.CreateOrGetLanguageAsync(request.TwoDigitCode!, request.FourDigitCode, request.Name);
            return Ok(response);
        }
    }
}
