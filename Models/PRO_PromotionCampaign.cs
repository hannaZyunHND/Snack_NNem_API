using System.ComponentModel.DataAnnotations.Schema;
using Snack_NNem_BE.Enums;

namespace Snack_NNem_BE.Models
{
    [Table("PRO_PromotionCampaign")]
    public class PRO_PromotionCampaign : Base
    {
        public string? Name { get; set; }
        public string? Url { get; set; }
        public string? UrlLandingPage { get; set; }
        public int? TotalPush { get; set; }
        public int? TotalSeen { get; set; }
        public string? pathBanner { get; set; }
        public string? pathGalleryArray { get; set; }
        public PRO_PromotionCampaignDisplayPosition? DisplayPosition { get; set; } // 1.HEADER, 2. POPUP, 3. FOOTER
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool? IsActive { get; set; }
    }
}
