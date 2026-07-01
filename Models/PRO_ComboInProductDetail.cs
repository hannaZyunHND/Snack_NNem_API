using System.ComponentModel.DataAnnotations.Schema;

namespace Snack_NNem_BE.Models
{
    [Table("PRO_ComboInProductDetail")]
    public class PRO_ComboInProductDetail : Base
    {
        public int? ComboId { get; set; }
        public int? ProductItemId { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? DefaultPrice { get; set; }
        public decimal? DiscountPrice { get; set; }
        public decimal? PriceAsCustomerPoint { get; set; }
    }
}

