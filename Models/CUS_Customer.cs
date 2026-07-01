using System.ComponentModel.DataAnnotations.Schema;
using Snack_NNem_BE.Enums;

namespace Snack_NNem_BE.Models
{
    [Table("CUS_Customer")]
    public class CUS_Customer : Base
    {
        public string? Name { get; set; }
        public string? EmailAddress { get; set; }
        public string? pathAvatar { get; set; }
        public string? PhoneNumber { get; set; }
        public decimal? CustomerPointLog { get; set; }
        public int? UserId { get; set; }
        public CUS_CustomerRegisterMethod? RegisterMethod { get; set; }
    }
}
