using System.ComponentModel.DataAnnotations.Schema;

namespace Snack_NNem_BE.Models
{
    [Table("CATE_ProductCategory")]
    public class CATE_ProductCategory : Base
    {
        public string? Name { get; set; }
        public string? Url { get; set; }
        public string? cfProductCategoryType { get; set; }
        public string? pathMenuIcon { get; set; }
        public string? pathAvatarIcon { get; set; }
        public string? pathBackground { get; set; }
        public string? pathGalleryArray { get; set; }
        public int? ParentId { get; set; }
    }
}
