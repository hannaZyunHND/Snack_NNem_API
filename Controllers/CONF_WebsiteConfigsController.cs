using Microsoft.AspNetCore.Mvc;
using Snack_NNem_BE.DTOs.CMS.CONF_WebsiteConfigs;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;
using Snack_NNem_BE.Services.CMS;

namespace Snack_NNem_BE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CONF_WebsiteConfigsController : BaseController<CONF_WebsiteConfig>
    {
        private readonly ICONF_WebsiteConfigService _confWebsiteConfigService;

        public CONF_WebsiteConfigsController(
            IBaseRepository<CONF_WebsiteConfig> baseRepository,
            ICONF_WebsiteConfigService confWebsiteConfigService,
            IConfiguration configuration,
            IWebHostEnvironment environment)
            : base(baseRepository, configuration, environment)
        {
            _confWebsiteConfigService = confWebsiteConfigService;
        }

        [HttpPost]
        [Route("createWithFile")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateWithFileAsync([FromForm] CONF_WebsiteConfigCreateWithFileRequestDTO request, CancellationToken cancellationToken)
        {
            var response = await _confWebsiteConfigService.CreateWithFileAsync(request, cancellationToken);
            return Ok(response);
        }

        [HttpPost]
        [Route("updateWithFile")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateWithFileAsync([FromForm] CONF_WebsiteConfigUpdateWithFileRequestDTO request, CancellationToken cancellationToken)
        {
            var response = await _confWebsiteConfigService.UpdateWithFileAsync(request, cancellationToken);
            if (response == null)
            {
                return NotFound(new { success = false, message = "Không tìm thấy CONF_WebsiteConfig" });
            }
            return Ok(response);
        }
    }
}
