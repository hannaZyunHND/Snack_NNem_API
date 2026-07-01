using Microsoft.AspNetCore.Http;

namespace Snack_NNem_BE.DTOs.CMS.CONF_WebsiteConfig_Translators
{
    public class CONF_WebsiteConfig_TranslatorUpdateWithFileRequestDTO
    {
        public int Id { get; set; }
        public int? WebsiteConfigId { get; set; }
        public int? LanguageId { get; set; }
        public string? TranslateValue { get; set; }

        // Gallery đang giữ lại (path)
        // Multipart: gửi nhiều dòng cùng key "currentGalleryArray"
        public List<string>? currentGalleryArray { get; set; }

        // Gallery mới upload thêm
        // Multipart: gửi nhiều dòng cùng key "newerGallery"
        public List<IFormFile>? newerGallery { get; set; }
    }
}

