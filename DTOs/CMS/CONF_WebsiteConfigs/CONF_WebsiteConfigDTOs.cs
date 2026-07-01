using Microsoft.AspNetCore.Http;

namespace Snack_NNem_BE.DTOs.CMS.CONF_WebsiteConfigs
{
    public class CONF_WebsiteConfigCreateWithFileRequestDTO
    {
        public string? cfPage { get; set; }
        public string? cfConfigType { get; set; }
        public string? ConfigName { get; set; }
        public string? ConfigDescription { get; set; }
        public string? ConfigKey { get; set; }
        public string? ConfigValue { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsUseForAllLanguage { get; set; }

        // Multipart: gửi nhiều dòng cùng key "galleryFiles"
        public List<IFormFile>? galleryFiles { get; set; }
    }

    public class CONF_WebsiteConfigUpdateWithFileRequestDTO
    {
        public int Id { get; set; }

        public string? cfPage { get; set; }
        public string? cfConfigType { get; set; }
        public string? ConfigName { get; set; }
        public string? ConfigDescription { get; set; }
        public string? ConfigKey { get; set; }
        public string? ConfigValue { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsUseForAllLanguage { get; set; }

        // Danh sách ảnh hiện tại (path) mà user giữ lại sau khi chỉnh sửa
        // Multipart: gửi nhiều dòng cùng key "currentGalleryArray"
        public List<string>? currentGalleryArray { get; set; }

        // Ảnh mới upload thêm
        // Multipart: gửi nhiều dòng cùng key "newerGallery"
        public List<IFormFile>? newerGallery { get; set; }
    }
}

