using Microsoft.AspNetCore.Http;

namespace Snack_NNem_BE.DTOs.CMS.CATE_PostCategories
{
    public class CATE_PostCategoryCreateWithFileRequestDTO
    {
        public string? Name { get; set; }
        public string? Url { get; set; }
        public string? cfPostCategoryType { get; set; }
        public int? ParentId { get; set; }

        public IFormFile? menuIconFile { get; set; }
        public IFormFile? avatarIconFile { get; set; }
        public IFormFile? backgroundFile { get; set; }
        public List<IFormFile>? galleryFiles { get; set; }
    }

    public class CATE_PostCategoryUpdateWithFileRequestDTO
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Url { get; set; }
        public string? cfPostCategoryType { get; set; }
        public int? ParentId { get; set; }

        public IFormFile? newerMenuIcon { get; set; }
        public IFormFile? newerAvatarIcon { get; set; }
        public IFormFile? newerBackground { get; set; }

        public List<string>? currentGalleryArray { get; set; }
        public List<IFormFile>? newerGallery { get; set; }
    }
}

