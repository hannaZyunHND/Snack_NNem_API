using System.ComponentModel.DataAnnotations.Schema;

namespace Snack_NNem_BE.Models
{
    [Table("VOU_VoucherUsedTransaction")]
    public class VOU_VoucherUsedTransaction : Base
    {
        public int? OrderId { get; set; }
        public int? CustomerId { get; set; }
        public int? VoucherGroupId { get; set; }
        public string? VoucherItemCode { get; set; }
        public DateTime? UsedTime { get; set; }
        public decimal? DiscountAmount { get; set; }
    }
}
