using System.ComponentModel.DataAnnotations.Schema;

namespace Snack_NNem_BE.Models
{
    [Table("FAB_FoodMenu_Translator")]
    public class FAB_FoodMenu_Translator : Base
    {
        public int? LanguageId { get; set; }
        public int? FoodMenuId { get; set; }
        public string? HeadingTitle { get; set; }
        public string? Description { get; set; }
        public string? Content { get; set; }
        public string? seoTitle { get; set; }
        public string? seoDescription { get; set; }
        public string? seoKeyword { get; set; }
        public string? seoSeoAuthor { get; set; }
        public string? seoSchema { get; set; }
    }
}
