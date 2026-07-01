using System.ComponentModel.DataAnnotations.Schema;

namespace Snack_NNem_BE.Models
{
    [Table("CONF_WebsiteConfig")]
    public class CONF_WebsiteConfig : Base
    {
        public string? cfPage { get; set; }
        public string? cfConfigType { get; set; }
        public string? ConfigName { get; set; }
        public string? ConfigDescription { get; set; }
        public string? ConfigKey { get; set; }
        public string? ConfigValue { get; set; }
        public string? pathGalleryArray { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsUseForAllLanguage { get; set; }
    }
}
