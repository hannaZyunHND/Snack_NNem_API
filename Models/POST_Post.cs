using System.ComponentModel.DataAnnotations.Schema;

namespace Snack_NNem_BE.Models
{
    [Table("POST_Post")]
    public class POST_Post : Base
    {
        public string? Name { get; set; }
        public string? Url { get; set; }
        public string? pathAvatar { get; set; }
        public string? cfPostType { get; set; }
        public bool? IsActive { get; set; }
    }
}
