using Microsoft.AspNetCore.Mvc;
using Snack_NNem_BE.DTOs.CMS.PRO_PromotionCampaigns;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;
using Snack_NNem_BE.Services.CMS;

namespace Snack_NNem_BE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PRO_PromotionCampaignsController : BaseController<PRO_PromotionCampaign>
    {
        private readonly IPRO_PromotionCampaignService _promotionCampaignService;

        public PRO_PromotionCampaignsController(
            IBaseRepository<PRO_PromotionCampaign> baseRepository,
            IPRO_PromotionCampaignService promotionCampaignService,
            IConfiguration configuration,
            IWebHostEnvironment environment)
            : base(baseRepository, configuration, environment)
        {
            _promotionCampaignService = promotionCampaignService;
        }

        [HttpPost]
        [Route("createWithFile")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateWithFileAsync([FromForm] PRO_PromotionCampaignCreateWithFileRequestDTO request, CancellationToken cancellationToken)
        {
            var response = await _promotionCampaignService.CreateWithFileAsync(request, cancellationToken);
            return Ok(response);
        }

        [HttpPost]
        [Route("updateWithFile")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateWithFileAsync([FromForm] PRO_PromotionCampaignUpdateWithFileRequestDTO request, CancellationToken cancellationToken)
        {
            var response = await _promotionCampaignService.UpdateWithFileAsync(request, cancellationToken);
            if (response == null)
            {
                return NotFound(new { success = false, message = "Không tìm thấy PRO_PromotionCampaign" });
            }
            return Ok(response);
        }
    }
}
