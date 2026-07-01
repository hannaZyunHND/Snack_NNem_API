using System.ComponentModel.DataAnnotations.Schema;

namespace Snack_NNem_BE.Models
{
    [Table("PRO_PromotionCampaign_Translator")]
    public class PRO_PromotionCampaign_Translator : Base
    {
        public int? PromotionCampaignId { get; set; }
        public int? LanguageId { get; set; }
        public string? HeadingTitle { get; set; }
        public string? Description { get; set; }
        public string? ContentBody { get; set; }
        public string? DesignBlockArray { get; set; } //[{title: "", description:"", galleryArray: "", group: ""}]
        public string? seoTitle { get; set; }
        public string? seoDescription { get; set; }
        public string? seoKeyword { get; set; }
        public string? seoSeoAuthor { get; set; }
        public string? seoSchema { get; set; }
    }
}
