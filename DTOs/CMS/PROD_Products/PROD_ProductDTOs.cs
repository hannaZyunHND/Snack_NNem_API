using Microsoft.AspNetCore.Http;
using Snack_NNem_BE.Models;

namespace Snack_NNem_BE.DTOs.CMS.PROD_Products
{
    public class PROD_ProductCreateWithFileAndListCategoryRequestDTO
    {
        public string? Name { get; set; }
        public string? Url { get; set; }
        public string? cfProductType { get; set; }
        public decimal? DefaultPrice { get; set; }
        public decimal? DiscountPrice { get; set; }
        public decimal? PriceAsCustomerPoint { get; set; }
        public string? Unit { get; set; }
        public decimal? NumberOfStock { get; set; }
        public bool? IsActive { get; set; }
        public int? ParentId { get; set; }

        public IFormFile? avatarFile { get; set; }
        public List<IFormFile>? galleryFiles { get; set; }
        public List<int>? CategoryIds { get; set; }
    }

    public class PROD_ProductUpdateWithFileAndListCategoryRequestDTO
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Url { get; set; }
        public string? cfProductType { get; set; }
        public decimal? DefaultPrice { get; set; }
        public decimal? DiscountPrice { get; set; }
        public decimal? PriceAsCustomerPoint { get; set; }
        public string? Unit { get; set; }
        public decimal? NumberOfStock { get; set; }
        public bool? IsActive { get; set; }
        public int? ParentId { get; set; }

        public IFormFile? newerAvatar { get; set; }
        public List<string>? currentGalleryArray { get; set; }
        public List<IFormFile>? newerGallery { get; set; }
        public List<int>? CategoryIds { get; set; }
    }

    public class PROD_ProductWithCategoryIdsResponseDTO
    {
        public PROD_Product? Product { get; set; }
        public List<int> CategoryIds { get; set; } = new();
    }
}

