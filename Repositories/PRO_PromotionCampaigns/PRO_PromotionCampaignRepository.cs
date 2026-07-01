using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Snack_NNem_BE.Data;
using Snack_NNem_BE.Models;

namespace Snack_NNem_BE.Repositories.PRO_PromotionCampaigns
{
    public interface IPRO_PromotionCampaignRepository : IBaseRepository<PRO_PromotionCampaign>
    {
    }

    public class PRO_PromotionCampaignRepository : BaseRepository<PRO_PromotionCampaign>, IPRO_PromotionCampaignRepository
    {
        public PRO_PromotionCampaignRepository(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment webHostEnvironment)
            : base(context, userManager, httpContextAccessor, webHostEnvironment)
        {
        }
    }
}
