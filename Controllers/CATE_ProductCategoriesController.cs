using Microsoft.AspNetCore.Mvc;
using Snack_NNem_BE.DTOs.CMS.CATE_ProductCategories;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;
using Snack_NNem_BE.Repositories.CATE_ProductCategories;
using Snack_NNem_BE.Services.CMS;

namespace Snack_NNem_BE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CATE_ProductCategoriesController : BaseController<CATE_ProductCategory>
    {
        private readonly ICATE_ProductCategoryService _cateProductCategoryService;
        private readonly ICATE_ProductCategoryRepository _cateProductCategoryRepository;

        public CATE_ProductCategoriesController(
            IBaseRepository<CATE_ProductCategory> baseRepository,
            ICATE_ProductCategoryService cateProductCategoryService,
            ICATE_ProductCategoryRepository cateProductCategoryRepository,
            IConfiguration configuration,
            IWebHostEnvironment environment)
            : base(baseRepository, configuration, environment)
        {
            _cateProductCategoryService = cateProductCategoryService;
            _cateProductCategoryRepository = cateProductCategoryRepository;
        }

        [HttpGet]
        [Route("getFlatTree")]
        public async Task<IActionResult> GetFlatTreeAsync()
        {
            var response = await _cateProductCategoryRepository.GetFlatTreeAsync();
            return Ok(response);
        }

        [HttpPost]
        [Route("createWithFile")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateWithFileAsync([FromForm] CATE_ProductCategoryCreateWithFileRequestDTO request, CancellationToken cancellationToken)
        {
            var response = await _cateProductCategoryService.CreateWithFileAsync(request, cancellationToken);
            return Ok(response);
        }

        [HttpPost]
        [Route("updateWithFile")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateWithFileAsync([FromForm] CATE_ProductCategoryUpdateWithFileRequestDTO request, CancellationToken cancellationToken)
        {
            var response = await _cateProductCategoryService.UpdateWithFileAsync(request, cancellationToken);
            if (response == null)
            {
                return NotFound(new { success = false, message = "Không tìm thấy CATE_ProductCategory" });
            }
            return Ok(response);
        }
    }
}
