using Microsoft.AspNetCore.Mvc;
using Snack_NNem_BE.DTOs.CMS.FAB_FoodMenuDetails;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;
using Snack_NNem_BE.Repositories.FAB_FoodMenuDetails;
using Snack_NNem_BE.Services.CMS;

namespace Snack_NNem_BE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FAB_FoodMenuDetailsController : BaseController<FAB_FoodMenuDetail>
    {
        private readonly IFAB_FoodMenuDetailRepository _foodMenuDetailRepository;
        private readonly IFAB_FoodMenuDetailService _foodMenuDetailService;

        public FAB_FoodMenuDetailsController(
            IBaseRepository<FAB_FoodMenuDetail> baseRepository,
            IFAB_FoodMenuDetailRepository foodMenuDetailRepository,
            IFAB_FoodMenuDetailService foodMenuDetailService,
            IConfiguration configuration,
            IWebHostEnvironment environment)
            : base(baseRepository, configuration, environment)
        {
            _foodMenuDetailRepository = foodMenuDetailRepository;
            _foodMenuDetailService = foodMenuDetailService;
        }

        [HttpGet]
        [Route("getMenuDetail/{foodMenuId}")]
        public async Task<IActionResult> GetMenuDetailAsync(int foodMenuId)
        {
            var response = await _foodMenuDetailRepository.GetMenuDetailByFoodMenuIdAsync(foodMenuId);
            return Ok(response);
        }

        [HttpPost]
        [Route("mergeMenu/{menuId}")]
        public async Task<IActionResult> MergeMenuAsync(int menuId, [FromBody] List<FAB_FoodMenuDetailMergeItemDTO> items)
        {
            var response = await _foodMenuDetailService.MergeMenuAsync(menuId, items);
            return Ok(response);
        }
    }
}
