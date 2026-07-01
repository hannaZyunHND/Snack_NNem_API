using System.ComponentModel.DataAnnotations.Schema;

namespace Snack_NNem_BE.Models
{
    [Table("PRO_ComboInProduct")]
    public class PRO_ComboInProduct : Base
    {
        public string? Name { get; set; }
        public string? Url { get; set; }
        public int? ProductId { get; set; }
        public string? pathGalleryArray { get; set; }
        public decimal? DefaultPrice { get; set; }
        public decimal? DiscountPrice { get; set; }
        public decimal? PriceAsCustomerPoint { get; set; }
        public bool? IsActive { get; set; }
    }
}

