using System.ComponentModel.DataAnnotations.Schema;

namespace Snack_NNem_BE.Models
{
    [Table("PRO_ProductInCategory")]
    public class PRO_ProductInCategory : Base
    {
        public int? ProductId { get; set; }
        public int? CategoryId { get; set; }
        public bool? IsMainCategory { get; set; }
    }
}
