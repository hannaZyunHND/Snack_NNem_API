using System.ComponentModel.DataAnnotations.Schema;

namespace Snack_NNem_BE.Models
{
    [Table("SEO_Author")]
    public class SEO_Author : Base
    {
        public string? Name { get; set; }
        public string? Url { get; set; }
        public string? pathAvatar { get; set; }
        public bool? IsActive { get; set; }
    }
}
