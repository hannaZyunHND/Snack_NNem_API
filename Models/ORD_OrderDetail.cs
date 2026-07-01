using System.ComponentModel.DataAnnotations.Schema;

namespace Snack_NNem_BE.Models
{
    [Table("ORD_OrderDetail")]
    public class ORD_OrderDetail : Base
    {
        public int? OrderId { get; set; }
        public int? ProductId { get; set; }
        public int? ComboId { get; set; }
        /// <summary>JSON mảng topping / nguyên liệu chọn (theo nghiệp vụ sản phẩm).</summary>
        public string? ChoosenIngredientArray { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? LogPrice { get; set; }
        public int? VoucherGroupUsedId { get; set; }
        public string? VoucherItemCode { get; set; }
    }
}
