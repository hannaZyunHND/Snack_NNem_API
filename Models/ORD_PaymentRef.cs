using System.ComponentModel.DataAnnotations.Schema;

namespace Snack_NNem_BE.Models
{
    [Table("ORD_PaymentRef")]
    public class ORD_PaymentRef : Base
    {
        public string? PaymentRef { get; set; }
        public string? PaymentObject { get; set; }
    }
}
