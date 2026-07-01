using System.ComponentModel.DataAnnotations.Schema;

namespace Snack_NNem_BE.Models
{
    [Table("PROD_Product")]
    public class PROD_Product : Base
    {
        public string? Name { get; set; }
        public string? Url { get; set; }
        public string? pathAvatar { get; set; }
        public string? pathGalleryArray { get; set; }
        public string? cfProductType { get; set; }
        public decimal? DefaultPrice { get; set; }
        public decimal? DiscountPrice { get; set; }
        public decimal? PriceAsCustomerPoint { get; set; }
        public string? Unit { get; set; }
        public decimal? NumberOfStock { get; set; }
        public bool? IsActive { get; set; }
        public int? ParentId { get; set; }
    }
}
