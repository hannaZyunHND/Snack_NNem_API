using Snack_NNem_BE.Enums;
using Snack_NNem_BE.Models;

namespace Snack_NNem_BE.DTOs.CMS.VOU_VoucherGroups
{
    public class VOU_VoucherGroupCreateWithItemsRequestDTO
    {
        public string? Name { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? PromotionCampaignId { get; set; }
        public int? QuantityItem { get; set; }
        public int? TotalUsageLimit { get; set; }
        public int? LimitPerCustomer { get; set; }
        public VOU_VoucherGroupDiscountType? DiscountType { get; set; }
        public decimal? DiscountValue { get; set; }
        public decimal? MaxDiscountValueAsCash { get; set; }
        public bool? IsActive { get; set; }
    }

    public class VOU_VoucherGroupCreateWithItemsResponseDTO
    {
        public VOU_VoucherGroup? VoucherGroup { get; set; }
        public List<VOU_VoucherItem> Items { get; set; } = new();
    }
}
