using System.ComponentModel.DataAnnotations.Schema;

namespace Snack_NNem_BE.Models
{
    [Table("FAB_FoodMenuDetail")]
    public class FAB_FoodMenuDetail : Base
    {
        public int? FoodMenuId { get; set; }
        public int? ProductId { get; set; }
        public int? DisplayOrder { get; set; }
        public bool? IsActive { get; set; }
    }
}
