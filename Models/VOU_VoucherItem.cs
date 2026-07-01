using System.ComponentModel.DataAnnotations.Schema;
using Snack_NNem_BE.Enums;

namespace Snack_NNem_BE.Models
{
    [Table("VOU_VoucherItem")]
    public class VOU_VoucherItem : Base
    {
        public int? VoucherGroupId { get; set; }
        public string? ItemCode { get; set; }
        public bool? IsAllowMultipleUsed { get; set; }
        public bool? IsShareToCustomer { get; set; }
        public VOU_VoucherItemSharingMethod? SharingMethod { get; set; } // 1. EMAIL, 2. MESSENGER, 3. SMS
        public int? NumberOfUsed { get; set; }
        public bool? IsActive { get; set; }
    }
}
