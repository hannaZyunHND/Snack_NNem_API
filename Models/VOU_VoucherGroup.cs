using System.ComponentModel.DataAnnotations.Schema;
using Snack_NNem_BE.Enums;

namespace Snack_NNem_BE.Models
{
    [Table("VOU_VoucherGroup")]
    public class VOU_VoucherGroup : Base
    {
        public string? Name { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? PromotionCampaignId { get; set; }
        public int? QuantityItem { get; set; }
        public int? TotalUsageLimit { get; set; }
        public int? LimitPerCustomer { get; set; }
        public VOU_VoucherGroupDiscountType? DiscountType { get; set; } // 1. CASH, 2. PERCENT
        public decimal? DiscountValue { get; set; }
        public decimal? MaxDiscountValueAsCash { get; set; }
        public bool? IsActive { get; set; }
    }
}
