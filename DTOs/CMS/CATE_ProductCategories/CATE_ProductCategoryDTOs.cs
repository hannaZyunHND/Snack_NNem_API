using Microsoft.AspNetCore.Http;

namespace Snack_NNem_BE.DTOs.CMS.CATE_ProductCategories
{
    public class CATE_ProductCategoryCreateWithFileRequestDTO
    {
        public string? Name { get; set; }
        public string? Url { get; set; }
        public string? cfProductCategoryType { get; set; }
        public int? ParentId { get; set; }

        // path đơn
        public IFormFile? menuIconFile { get; set; }
        public IFormFile? avatarIconFile { get; set; }
        public IFormFile? backgroundFile { get; set; }

        // path array
        public List<IFormFile>? galleryFiles { get; set; }
    }

    public class CATE_ProductCategoryUpdateWithFileRequestDTO
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Url { get; set; }
        public string? cfProductCategoryType { get; set; }
        public int? ParentId { get; set; }

        // path đơn: null thì giữ nguyên, có file thì thay
        public IFormFile? newerMenuIcon { get; set; }
        public IFormFile? newerAvatarIcon { get; set; }
        public IFormFile? newerBackground { get; set; }

        // path array: ảnh hiện tại giữ lại + ảnh mới
        public List<string>? currentGalleryArray { get; set; }
        public List<IFormFile>? newerGallery { get; set; }
    }
}

