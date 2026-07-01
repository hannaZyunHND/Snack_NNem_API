using Microsoft.AspNetCore.Mvc;
using Snack_NNem_BE.DTOs.CMS.PROD_Products;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;
using Snack_NNem_BE.Services.CMS;

namespace Snack_NNem_BE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PROD_ProductsController : BaseController<PROD_Product>
    {
        private readonly IPROD_ProductService _prodProductService;

        public PROD_ProductsController(
            IBaseRepository<PROD_Product> baseRepository,
            IPROD_ProductService prodProductService,
            IConfiguration configuration,
            IWebHostEnvironment environment)
            : base(baseRepository, configuration, environment)
        {
            _prodProductService = prodProductService;
        }

        [HttpPost]
        [Route("createWithFileAndListCategory")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateWithFileAndListCategoryAsync([FromForm] PROD_ProductCreateWithFileAndListCategoryRequestDTO request, CancellationToken cancellationToken)
        {
            var response = await _prodProductService.CreateWithFileAndListCategoryAsync(request, cancellationToken);
            return Ok(response);
        }

        [HttpPost]
        [Route("updateWithFileAndListCategory")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateWithFileAndListCategoryAsync([FromForm] PROD_ProductUpdateWithFileAndListCategoryRequestDTO request, CancellationToken cancellationToken)
        {
            var response = await _prodProductService.UpdateWithFileAndListCategoryAsync(request, cancellationToken);
            if (response == null)
            {
                return NotFound(new { success = false, message = "Không tìm thấy PROD_Product" });
            }
            return Ok(response);
        }

        [HttpGet]
        [Route("getByIdWithListCategory/{id}")]
        public async Task<IActionResult> GetByIdWithListCategoryAsync(int id)
        {
            var response = await _prodProductService.GetByIdWithListCategoryAsync(id);
            if (response == null)
            {
                return NotFound(new { success = false, message = "Không tìm thấy PROD_Product" });
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("clone/{id}")]
        public async Task<IActionResult> CloneAsync(int id)
        {
            var response = await _prodProductService.CloneAsync(id);
            if (response == null)
            {
                return NotFound(new { success = false, message = "Không tìm thấy PROD_Product" });
            }
            return Ok(response);
        }
    }
}
