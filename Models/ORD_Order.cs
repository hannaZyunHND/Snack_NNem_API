using System.ComponentModel.DataAnnotations.Schema;
using Snack_NNem_BE.Enums;

namespace Snack_NNem_BE.Models
{
    [Table("ORD_Order")]
    public class ORD_Order : Base
    {
        public string? OrderCode { get; set; }
        public int? CustomerId { get; set; }
        public int? LanguageId { get; set; }
        public decimal? LogPriceAsCash { get; set; }
        public decimal? LogPriceAsCustomerPoint { get; set; }
        public string? ShippingAddress { get; set; }
        /// <summary>Ghi chú / trạng thái luồng đơn (JSON hoặc text tùy nghiệp vụ).</summary>
        public string? OrderNode { get; set; }
        public string? PaymentMethod { get; set; }
        public ORD_OrderPaymentStatus? PaymentStatus { get; set; }
        public string? PaymentRefKey { get; set; }
        public decimal? CalculateCustomerPoint { get; set; }
        public int? VoucherGroupUsedId { get; set; }
        public string? VoucherItemCode { get; set; }
    }
}
