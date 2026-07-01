using System.ComponentModel.DataAnnotations.Schema;

namespace Snack_NNem_BE.Models
{
    [Table("CONF_WebsiteConfig_Translator")]
    public class CONF_WebsiteConfig_Translator : Base
    {
        public int? WebsiteConfigId { get; set; }
        public int? LanguageId { get; set; }
        public string? TranslateValue { get; set; }
        public string? pathGalleryArray { get; set; }
    }
}
