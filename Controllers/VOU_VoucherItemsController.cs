using Microsoft.AspNetCore.Mvc;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;
using Snack_NNem_BE.Repositories.VOU_VoucherItems;

namespace Snack_NNem_BE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VOU_VoucherItemsController : BaseController<VOU_VoucherItem>
    {
        private readonly IVOU_VoucherItemRepository _voucherItemRepository;

        public VOU_VoucherItemsController(
            IBaseRepository<VOU_VoucherItem> baseRepository,
            IVOU_VoucherItemRepository voucherItemRepository,
            IConfiguration configuration,
            IWebHostEnvironment environment)
            : base(baseRepository, configuration, environment)
        {
            _voucherItemRepository = voucherItemRepository;
        }

        [HttpGet]
        [Route("getByVoucherGroupId/{voucherGroupId}")]
        public async Task<IActionResult> GetByVoucherGroupIdAsync(int voucherGroupId, CancellationToken cancellationToken)
        {
            var response = await _voucherItemRepository.GetByVoucherGroupIdAsync(voucherGroupId, cancellationToken);
            return Ok(response);
        }
    }
}
