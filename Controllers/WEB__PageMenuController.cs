using Microsoft.AspNetCore.Mvc;
using Snack_NNem_BE.DTOs.WEB;
using Snack_NNem_BE.Services.WEB;

namespace Snack_NNem_BE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WEB__PageMenuController : ControllerBase
    {
        private readonly IMenuService _menuService;

        public WEB__PageMenuController(IMenuService menuService)
        {
            _menuService = menuService;
        }

        [HttpPost]
        [Route("getMenuInMenuPage")]
        public async Task<IActionResult> GetMenuInMenuPageAsync([FromBody] RequestGetMenuInMenuPage request)
        {
            var response = await _menuService.GetMenuInMenuPageAsync(request);
            return Ok(response);
        }
    }
}

