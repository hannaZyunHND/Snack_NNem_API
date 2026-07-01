using System.ComponentModel.DataAnnotations.Schema;

namespace Snack_NNem_BE.Models
{
    [Table("POST_PostInCategory")]
    public class POST_PostInCategory : Base
    {
        public int? PostId { get; set; }
        public int? PostCategoryId { get; set; }
        public bool? IsMainCategory { get; set; }
    }
}
