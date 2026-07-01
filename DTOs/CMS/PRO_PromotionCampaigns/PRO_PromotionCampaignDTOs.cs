using Microsoft.AspNetCore.Http;
using Snack_NNem_BE.Enums;

namespace Snack_NNem_BE.DTOs.CMS.PRO_PromotionCampaigns
{
    public class PRO_PromotionCampaignCreateWithFileRequestDTO
    {
        public string? Name { get; set; }
        public string? Url { get; set; }
        public string? UrlLandingPage { get; set; }
        public int? TotalPush { get; set; }
        public int? TotalSeen { get; set; }
        public PRO_PromotionCampaignDisplayPosition? DisplayPosition { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool? IsActive { get; set; }

        public IFormFile? bannerFile { get; set; }
        public List<IFormFile>? galleryFiles { get; set; }
    }

    public class PRO_PromotionCampaignUpdateWithFileRequestDTO
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Url { get; set; }
        public string? UrlLandingPage { get; set; }
        public int? TotalPush { get; set; }
        public int? TotalSeen { get; set; }
        public PRO_PromotionCampaignDisplayPosition? DisplayPosition { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool? IsActive { get; set; }

        public string? currentBannerPath { get; set; }
        public IFormFile? newerBanner { get; set; }
        public List<string>? currentGalleryArray { get; set; }
        public List<IFormFile>? newerGallery { get; set; }
    }
}
