using Microsoft.AspNetCore.Mvc;
using Snack_NNem_BE.DTOs.WEB;
using Snack_NNem_BE.Services.WEB;

namespace Snack_NNem_BE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WEB__PageHomeController : ControllerBase
    {
        private readonly IMenuService _menuService;

        public WEB__PageHomeController(IMenuService menuService)
        {
            _menuService = menuService;
        }

        [HttpPost]
        [Route("getMenuInHomePage")]
        public async Task<IActionResult> GetMenuInHomePageAsync([FromBody] RequestGetMenuInHomePage request)
        {
            var response = await _menuService.GetMenuInHomePageAsync(request);
            return Ok(response);
        }
    }
}
