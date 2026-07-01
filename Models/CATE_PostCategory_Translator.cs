using System.ComponentModel.DataAnnotations.Schema;

namespace Snack_NNem_BE.Models
{
    [Table("CATE_PostCategory_Translator")]
    public class CATE_PostCategory_Translator : Base
    {
        public int? PostCategoryId { get; set; }
        public int? LanguageId { get; set; }
        public string? HeadingTitle { get; set; }
        public string? Description { get; set; }
        public string? ContentBody { get; set; }
        public string? TableOfContent { get; set; }
        public string? seoTitle { get; set; }
        public string? seoDescription { get; set; }
        public string? seoKeyword { get; set; }
        public int? seoAuthorId { get; set; }
        public string? seoSchema { get; set; }
    }
}
