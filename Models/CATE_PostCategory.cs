using System.ComponentModel.DataAnnotations.Schema;

namespace Snack_NNem_BE.Models
{
    [Table("CATE_PostCategory")]
    public class CATE_PostCategory : Base
    {
        public string? Name { get; set; }
        public string? Url { get; set; }
        public string? cfPostCategoryType { get; set; }
        public string? pathMenuIcon { get; set; }
        public string? pathAvatarIcon { get; set; }
        public string? pathBackground { get; set; }
        public string? pathGalleryArray { get; set; }
        public int? ParentId { get; set; }
    }
}
