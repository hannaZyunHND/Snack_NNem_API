using Microsoft.AspNetCore.Mvc;
using Snack_NNem_BE.DTOs.CMS.MENU_HeaderMenus;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;
using Snack_NNem_BE.Services.CMS;

namespace Snack_NNem_BE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MENU_HeaderMenusController : BaseController<MENU_HeaderMenu>
    {
        private readonly IMENU_HeaderMenuService _menuHeaderMenuService;

        public MENU_HeaderMenusController(
            IBaseRepository<MENU_HeaderMenu> baseRepository,
            IMENU_HeaderMenuService menuHeaderMenuService,
            IConfiguration configuration,
            IWebHostEnvironment environment)
            : base(baseRepository, configuration, environment)
        {
            _menuHeaderMenuService = menuHeaderMenuService;
        }

        [HttpPost]
        [Route("createWithFile")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateWithFileAsync([FromForm] MENU_HeaderMenuCreateWithFileRequestDTO request, CancellationToken cancellationToken)
        {
            var response = await _menuHeaderMenuService.CreateWithFileAsync(request, cancellationToken);
            return Ok(response);
        }

        [HttpPost]
        [Route("updateWithFile")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateWithFileAsync([FromForm] MENU_HeaderMenuUpdateWithFileRequestDTO request, CancellationToken cancellationToken)
        {
            var response = await _menuHeaderMenuService.UpdateWithFileAsync(request, cancellationToken);
            if (response == null)
            {
                return NotFound(new { success = false, message = "Không tìm thấy MENU_HeaderMenu" });
            }
            return Ok(response);
        }
    }
}

