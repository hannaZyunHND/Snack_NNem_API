using Microsoft.AspNetCore.Mvc;
using Snack_NNem_BE.DTOs.CMS.CATE_PostCategories;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;
using Snack_NNem_BE.Repositories.CATE_PostCategories;
using Snack_NNem_BE.Services.CMS;

namespace Snack_NNem_BE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CATE_PostCategoriesController : BaseController<CATE_PostCategory>
    {
        private readonly ICATE_PostCategoryService _catePostCategoryService;
        private readonly ICATE_PostCategoryRepository _catePostCategoryRepository;

        public CATE_PostCategoriesController(
            IBaseRepository<CATE_PostCategory> baseRepository,
            ICATE_PostCategoryService catePostCategoryService,
            ICATE_PostCategoryRepository catePostCategoryRepository,
            IConfiguration configuration,
            IWebHostEnvironment environment)
            : base(baseRepository, configuration, environment)
        {
            _catePostCategoryService = catePostCategoryService;
            _catePostCategoryRepository = catePostCategoryRepository;
        }

        [HttpGet]
        [Route("getFlatTree")]
        public async Task<IActionResult> GetFlatTreeAsync()
        {
            var response = await _catePostCategoryRepository.GetFlatTreeAsync();
            return Ok(response);
        }

        [HttpPost]
        [Route("createWithFile")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateWithFileAsync([FromForm] CATE_PostCategoryCreateWithFileRequestDTO request, CancellationToken cancellationToken)
        {
            var response = await _catePostCategoryService.CreateWithFileAsync(request, cancellationToken);
            return Ok(response);
        }

        [HttpPost]
        [Route("updateWithFile")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateWithFileAsync([FromForm] CATE_PostCategoryUpdateWithFileRequestDTO request, CancellationToken cancellationToken)
        {
            var response = await _catePostCategoryService.UpdateWithFileAsync(request, cancellationToken);
            if (response == null)
            {
                return NotFound(new { success = false, message = "Không tìm thấy CATE_PostCategory" });
            }
            return Ok(response);
        }
    }
}
