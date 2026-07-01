using System.ComponentModel.DataAnnotations.Schema;
using Snack_NNem_BE.Enums;

namespace Snack_NNem_BE.Models
{
    [Table("CUS_CustomerPoint_Transaction")]
    public class CUS_CustomerPoint_Transaction : Base
    {
        public int? CustomerId { get; set; }
        public string? TransactionCode { get; set; }
        public int? OrderId { get; set; }
        public CUS_CustomerPoint_TransactionOperator? Operator { get; set; }
        public decimal? PointLog { get; set; }
    }
}
