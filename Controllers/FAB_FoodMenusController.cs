using Microsoft.AspNetCore.Mvc;
using Snack_NNem_BE.DTOs.CMS.FAB_FoodMenus;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;
using Snack_NNem_BE.Services.CMS;

namespace Snack_NNem_BE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FAB_FoodMenusController : BaseController<FAB_FoodMenu>
    {
        private readonly IFAB_FoodMenuService _foodMenuService;

        public FAB_FoodMenusController(
            IBaseRepository<FAB_FoodMenu> baseRepository,
            IFAB_FoodMenuService foodMenuService,
            IConfiguration configuration,
            IWebHostEnvironment environment)
            : base(baseRepository, configuration, environment)
        {
            _foodMenuService = foodMenuService;
        }

        [HttpPost]
        [Route("createWithFile")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateWithFileAsync([FromForm] FAB_FoodMenuCreateWithFileRequestDTO request, CancellationToken cancellationToken)
        {
            var response = await _foodMenuService.CreateWithFileAsync(request, cancellationToken);
            return Ok(response);
        }

        [HttpPost]
        [Route("updateWithFile")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateWithFileAsync([FromForm] FAB_FoodMenuUpdateWithFileRequestDTO request, CancellationToken cancellationToken)
        {
            var response = await _foodMenuService.UpdateWithFileAsync(request, cancellationToken);
            if (response == null)
            {
                return NotFound(new { success = false, message = "Không tìm thấy FAB_FoodMenu" });
            }
            return Ok(response);
        }
    }
}
