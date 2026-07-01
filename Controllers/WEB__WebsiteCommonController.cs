using Microsoft.AspNetCore.Mvc;
using Snack_NNem_BE.DTOs.WEB;
using Snack_NNem_BE.Services.WEB;

namespace Snack_NNem_BE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WEB__WebsiteCommonController : ControllerBase
    {
        private readonly IWebsiteCommonService _websiteCommonService;

        public WEB__WebsiteCommonController(IWebsiteCommonService websiteCommonService)
        {
            _websiteCommonService = websiteCommonService;
        }

        [HttpPost]
        [Route("getListWebsiteConfigByListConfigKey")]
        public async Task<IActionResult> GetListWebsiteConfigByListConfigKeyAsync([FromBody] RequestGetListWebsiteConfigByListConfigKey request)
        {
            var response = await _websiteCommonService.GetListWebsiteConfigByListConfigKeyAsync(request);
            return Ok(response);
        }

        [HttpPost]
        [Route("getSystemWebsiteMenu")]
        public async Task<IActionResult> GetSystemWebsiteMenuAsync([FromBody] RequestGetSystemWebsiteMenu request)
        {
            var response = await _websiteCommonService.GetSystemWebsiteMenu(request);
            return Ok(response);
        }
    }
}
