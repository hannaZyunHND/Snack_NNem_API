using Microsoft.AspNetCore.Mvc;
using Snack_NNem_BE.DTOs.CMS.PRO_ComboInProducts;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;
using Snack_NNem_BE.Repositories.PRO_ComboInProducts;
using Snack_NNem_BE.Services.CMS;

namespace Snack_NNem_BE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PRO_ComboInProductsController : BaseController<PRO_ComboInProduct>
    {
        private readonly IPRO_ComboInProductRepository _comboRepository;
        private readonly IPRO_ComboInProductService _comboService;

        public PRO_ComboInProductsController(
            IBaseRepository<PRO_ComboInProduct> baseRepository,
            IPRO_ComboInProductRepository comboRepository,
            IPRO_ComboInProductService comboService,
            IConfiguration configuration,
            IWebHostEnvironment environment)
            : base(baseRepository, configuration, environment)
        {
            _comboRepository = comboRepository;
            _comboService = comboService;
        }

        [HttpGet]
        [Route("getByProductId/{productId}")]
        public async Task<IActionResult> GetByProductIdAsync(int productId)
        {
            var response = await _comboRepository.GetByProductIdAsync(productId);
            return Ok(response);
        }

        [HttpPost]
        [Route("createWithFileAndListDetail")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateWithFileAndListDetailAsync([FromForm] PRO_ComboInProductCreateWithFileAndListDetailRequestDTO request, CancellationToken cancellationToken)
        {
            try
            {
                var response = await _comboService.CreateWithFileAndListDetailAsync(request, cancellationToken);
                return Ok(response);
            }
            catch (ComboDuplicateProductItemsException)
            {
                return StatusCode(500, new { success = false, message = "Combo đã có trước đó" });
            }
        }

        [HttpPost]
        [Route("updateWithFileAndListDetail")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateWithFileAndListDetailAsync([FromForm] PRO_ComboInProductUpdateWithFileAndListDetailRequestDTO request, CancellationToken cancellationToken)
        {
            try
            {
                var response = await _comboService.UpdateWithFileAndListDetailAsync(request, cancellationToken);
                if (response == null)
                {
                    return NotFound(new { success = false, message = "Không tìm thấy PRO_ComboInProduct" });
                }
                return Ok(response);
            }
            catch (ComboDuplicateProductItemsException)
            {
                return StatusCode(500, new { success = false, message = "Combo đã có trước đó" });
            }
        }

        [HttpGet]
        [Route("getByIdWithListDetail/{id}")]
        public async Task<IActionResult> GetByIdWithListDetailAsync(int id)
        {
            var response = await _comboService.GetByIdWithListDetailAsync(id);
            if (response == null)
            {
                return NotFound(new { success = false, message = "Không tìm thấy PRO_ComboInProduct" });
            }
            return Ok(response);
        }
    }
}

