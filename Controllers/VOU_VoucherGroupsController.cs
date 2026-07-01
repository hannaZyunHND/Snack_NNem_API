using Microsoft.AspNetCore.Mvc;
using Snack_NNem_BE.DTOs.CMS.VOU_VoucherGroups;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;
using Snack_NNem_BE.Services.CMS;

namespace Snack_NNem_BE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VOU_VoucherGroupsController : BaseController<VOU_VoucherGroup>
    {
        private readonly IVOU_VoucherGroupService _voucherGroupService;

        public VOU_VoucherGroupsController(
            IBaseRepository<VOU_VoucherGroup> baseRepository,
            IVOU_VoucherGroupService voucherGroupService,
            IConfiguration configuration,
            IWebHostEnvironment environment)
            : base(baseRepository, configuration, environment)
        {
            _voucherGroupService = voucherGroupService;
        }

        [HttpPost]
        [Route("createWithItems")]
        public async Task<IActionResult> CreateWithItemsAsync([FromBody] VOU_VoucherGroupCreateWithItemsRequestDTO request, CancellationToken cancellationToken)
        {
            try
            {
                var response = await _voucherGroupService.CreateWithItemsAsync(request, cancellationToken);
                return Ok(response);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }
}
