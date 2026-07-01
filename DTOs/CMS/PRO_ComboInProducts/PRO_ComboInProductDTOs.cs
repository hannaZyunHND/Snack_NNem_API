using Microsoft.AspNetCore.Http;

namespace Snack_NNem_BE.DTOs.CMS.PRO_ComboInProducts
{
    public class PRO_ComboInProductDetailItemDTO
    {
        public int? ProductItemId { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? DefaultPrice { get; set; }
        public decimal? DiscountPrice { get; set; }
        public decimal? PriceAsCustomerPoint { get; set; }
    }

    public class PRO_ComboInProductCreateWithFileAndListDetailRequestDTO
    {
        public string? Name { get; set; }
        public string? Url { get; set; }
        public int? ProductId { get; set; }
        public decimal? DefaultPrice { get; set; }
        public decimal? DiscountPrice { get; set; }
        public decimal? PriceAsCustomerPoint { get; set; }
        public bool? IsActive { get; set; }

        public List<IFormFile>? galleryFiles { get; set; }
        public List<PRO_ComboInProductDetailItemDTO>? Details { get; set; }
    }

    public class PRO_ComboInProductUpdateWithFileAndListDetailRequestDTO
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Url { get; set; }
        public int? ProductId { get; set; }
        public decimal? DefaultPrice { get; set; }
        public decimal? DiscountPrice { get; set; }
        public decimal? PriceAsCustomerPoint { get; set; }
        public bool? IsActive { get; set; }

        public List<string>? currentGalleryArray { get; set; }
        public List<IFormFile>? newerGallery { get; set; }
        public List<PRO_ComboInProductDetailItemDTO>? Details { get; set; }
    }

    public class PRO_ComboInProductWithListDetailResponseDTO
    {
        public object? Combo { get; set; }
        public List<object> Details { get; set; } = new();
    }
}

